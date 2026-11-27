using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using LethalLegends.Tracking;

namespace LethalLegends.Network
{
    public static class EnemyCombatNetworkSync
    {
        private const string SubmitMessage = "LL_CombatSubmit";
        private const string UpdateMessage = "LL_CombatUpdate";

        private static NetworkManager? registeredManager;

        private static readonly HashSet<ulong> ReportedDamage = new();
        private static readonly HashSet<ulong> ReportedDeaths = new();

        public static void Initialize(NetworkManager manager)
        {
            if (registeredManager == manager)
                return;

            Shutdown();

            registeredManager = manager;

            manager.CustomMessagingManager.RegisterNamedMessageHandler(
                SubmitMessage,
                OnCombatSubmit
            );

            manager.CustomMessagingManager.RegisterNamedMessageHandler(
                UpdateMessage,
                OnCombatUpdate
            );
        }

        public static void ReportAttack(EnemyAI enemy, bool killed)
        {
            var manager = registeredManager;

            if (manager == null || !manager.IsListening)
                return;

            if (enemy == null || !enemy.IsSpawned)
                return;

            ulong enemyId = enemy.NetworkObjectId;

            var reported = killed
                ? ReportedDeaths
                : ReportedDamage;

            if (!reported.Add(enemyId))
                return;

            if (manager.IsServer)
            {
                BroadcastAttack(
                    enemyId,
                    manager.LocalClientId,
                    killed
                );

                return;
            }

            using var writer = new FastBufferWriter(
                9,
                Allocator.Temp
            );

            writer.WriteValueSafe(enemyId);
            writer.WriteValueSafe(killed);

            manager.CustomMessagingManager.SendNamedMessage(
                SubmitMessage,
                NetworkManager.ServerClientId,
                writer
            );
        }

        private static void OnCombatSubmit(
            ulong senderClientId,
            FastBufferReader reader)
        {
            var manager = registeredManager;

            if (manager == null || !manager.IsServer)
                return;

            if (!reader.TryBeginRead(9))
                return;

            reader.ReadValueSafe(out ulong enemyId);
            reader.ReadValueSafe(out bool killed);

            if (!manager.SpawnManager.SpawnedObjects.TryGetValue(
                enemyId, out var networkObject))
                return;

            if (networkObject.GetComponent<EnemyAI>() == null)
                return;

            BroadcastAttack(enemyId, senderClientId, killed);
        }

        private static void BroadcastAttack(
            ulong enemyId,
            ulong victimClientId,
            bool killed)
        {
            var manager = registeredManager;

            if (manager == null || !manager.IsServer)
                return;

            // Traitement local pour l'hôte.
            ApplyAttack(enemyId, victimClientId, killed);

            // Synchronisation avec les autres clients.
            using var writer = new FastBufferWriter(
                17,
                Allocator.Temp
            );

            writer.WriteValueSafe(enemyId);
            writer.WriteValueSafe(victimClientId);
            writer.WriteValueSafe(killed);

            manager.CustomMessagingManager.SendNamedMessageToAll(
                UpdateMessage,
                writer
            );
        }

        private static void OnCombatUpdate(
            ulong senderClientId,
            FastBufferReader reader)
        {
            var manager = registeredManager;

            if (manager == null)
                return;

            if (senderClientId != NetworkManager.ServerClientId)
                return;

            // L'hôte a déjà traité l'événement dans BroadcastAttack.
            if (manager.IsServer)
                return;

            if (!reader.TryBeginRead(17))
                return;

            reader.ReadValueSafe(out ulong enemyId);
            reader.ReadValueSafe(out ulong victimClientId);
            reader.ReadValueSafe(out bool killed);

            ApplyAttack(enemyId, victimClientId, killed);
        }

        private static void ApplyAttack(
            ulong enemyId,
            ulong victimClientId,
            bool killed)
        {
            var manager = registeredManager;

            if (manager == null ||
                victimClientId == manager.LocalClientId)
                return;

            if (!manager.SpawnManager.SpawnedObjects.TryGetValue(
                enemyId, out var networkObject))
                return;

            var enemy = networkObject.GetComponent<EnemyAI>();

            if (enemy == null)
                return;

            var players = StartOfRound.Instance?.allPlayerScripts;

            if (players == null)
                return;

            foreach (var player in players)
            {
                if (player == null ||
                    player.actualClientId != victimClientId)
                    continue;

                if (killed)
                {
                    EnemyCombatTracker.RecordTeammateDeath(
                        enemy,
                        player
                    );
                }
                else
                {
                    EnemyCombatTracker.RecordTeammateDamage(
                        enemy,
                        player
                    );
                }

                break;
            }
        }

        public static void ResetRound()
        {
            ReportedDamage.Clear();
            ReportedDeaths.Clear();
        }

        public static void Shutdown()
        {
            if (registeredManager != null &&
                registeredManager.CustomMessagingManager != null)
            {
                registeredManager.CustomMessagingManager
                    .UnregisterNamedMessageHandler(SubmitMessage);

                registeredManager.CustomMessagingManager
                    .UnregisterNamedMessageHandler(UpdateMessage);
            }

            registeredManager = null;

            ResetRound();
        }
    }
}