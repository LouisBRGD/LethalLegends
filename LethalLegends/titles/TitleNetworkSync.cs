
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using LethalLegends.Network;

namespace LethalLegends.Titles
{
    public static class TitleNetworkSync
    {
        private const string SubmitMessage = "LL_TitleSubmit";
        private const string UpdateMessage = "LL_TitleUpdate";

        private const int MaxTitleLength = 128;
        private const int BufferSize = 2048;

        private static NetworkManager? registeredManager;

        public static void Initialize(NetworkManager manager)
        {
            if (registeredManager == manager)
                return;

            Shutdown();

            registeredManager = manager;
            EnemyCombatNetworkSync.Initialize(manager);

            manager.CustomMessagingManager.RegisterNamedMessageHandler(
                SubmitMessage,
                OnTitleSubmit
            );

            manager.CustomMessagingManager.RegisterNamedMessageHandler(
                UpdateMessage,
                OnTitleUpdate
            );

            manager.OnClientConnectedCallback += OnClientConnected;
            manager.OnClientDisconnectCallback += OnClientDisconnected;

            LethalLegendsPlugin.Log.LogInfo(
                "Synchronisation des titres enregistrée !"
            );
        }

        public static void SendLocalTitle()
        {
            NetworkManager? manager = registeredManager;

            if (manager == null || !manager.IsListening)
                return;

            string title = TitleManager.GetSelectedTitle();

            if (manager.IsServer)
            {
                TitleNetworkManager.SetPlayerTitle(
                    manager.LocalClientId,
                    title
                );

                BroadcastTitle(manager.LocalClientId, title);
                return;
            }

            using var writer = new FastBufferWriter(
                BufferSize,
                Allocator.Temp
            );

            writer.WriteValueSafe(title);

            manager.CustomMessagingManager.SendNamedMessage(
                SubmitMessage,
                NetworkManager.ServerClientId,
                writer
            );
        }

        private static void OnTitleSubmit(
            ulong senderClientId,
            FastBufferReader reader)
        {
            NetworkManager? manager = registeredManager;

            if (manager == null || !manager.IsServer)
                return;

            reader.ReadValueSafe(out string title);

            if (title.Length > MaxTitleLength)
                return;

            TitleNetworkManager.SetPlayerTitle(
                senderClientId,
                title
            );

            BroadcastTitle(senderClientId, title);
        }

        private static void BroadcastTitle(
            ulong playerId,
            string title)
        {
            NetworkManager? manager = registeredManager;

            if (manager == null || !manager.IsServer)
                return;

            using var writer = new FastBufferWriter(
                BufferSize,
                Allocator.Temp
            );

            writer.WriteValueSafe(playerId);
            writer.WriteValueSafe(title);

            manager.CustomMessagingManager.SendNamedMessageToAll(
                UpdateMessage,
                writer
            );
        }

        private static void OnTitleUpdate(
            ulong senderClientId,
            FastBufferReader reader)
        {
            NetworkManager? manager = registeredManager;

            if (manager == null)
                return;

            // Seul le serveur est autorisé à publier
            // les titres des autres joueurs.
            if (senderClientId != NetworkManager.ServerClientId)
                return;

            reader.ReadValueSafe(out ulong playerId);
            reader.ReadValueSafe(out string title);

            if (title.Length > MaxTitleLength)
                return;

            TitleNetworkManager.SetPlayerTitle(
                playerId,
                title
            );
        }

        private static void OnClientConnected(ulong clientId)
        {
            NetworkManager? manager = registeredManager;

            if (manager == null)
                return;

            if (clientId == manager.LocalClientId)
            {
                SendLocalTitle();
            }

            if (!manager.IsServer)
                return;

            // Le nouvel arrivant reçoit tous les titres
            // déjà connus du serveur.
            foreach (KeyValuePair<ulong, string> entry
                in TitleNetworkManager.GetAllPlayerTitles())
            {
                using var writer = new FastBufferWriter(
                    BufferSize,
                    Allocator.Temp
                );

                writer.WriteValueSafe(entry.Key);
                writer.WriteValueSafe(entry.Value);

                manager.CustomMessagingManager.SendNamedMessage(
                    UpdateMessage,
                    clientId,
                    writer
                );
            }
        }

        private static void OnClientDisconnected(ulong clientId)
        {
            TitleNetworkManager.RemovePlayer(clientId);
        }

        public static void Shutdown()
        {
            if (registeredManager != null)
            {
                NetworkManager manager = registeredManager;

                if (manager.CustomMessagingManager != null)
                {
                    manager.CustomMessagingManager
                        .UnregisterNamedMessageHandler(SubmitMessage);

                    manager.CustomMessagingManager
                        .UnregisterNamedMessageHandler(UpdateMessage);
                }

                manager.OnClientConnectedCallback -= OnClientConnected;
                manager.OnClientDisconnectCallback -= OnClientDisconnected;
                EnemyCombatNetworkSync.Shutdown();
            }

            registeredManager = null;
            TitleNetworkManager.Clear();
        }
    }
}
