using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;
using System.Collections.Generic;
using UnityEngine;
using LethalLegends.Achievements;

namespace LethalLegends.Patches
{
    public static class SpecialKillPatches
    {
        private static readonly Dictionary<CentipedeAI, (PlayerControllerB victim, float hitTime)> PendingRescues = new();
        private static readonly Dictionary<FlowermanAI, (int playerId, float time)> BrackenProvocations = new();

        private static readonly Dictionary<PlayerControllerB, float> PendingFriendlyKills = new();

        public static void ResetRound()
        {
            PendingRescues.Clear();
            BrackenProvocations.Clear();
            PendingFriendlyKills.Clear();
        }
        [HarmonyPatch(typeof(JetpackItem), "ActivateJetpack")]
        private static class JetpackActivationPatch
        {
            private static void Postfix(
                JetpackItem __instance,
                bool ___jetpackActivated)
            {
                var player = GameNetworkManager.Instance
                    ?.localPlayerController;

                if (player == null ||
                    __instance.playerHeldBy != player ||
                    !___jetpackActivated)
                    return;

                KillTracker.RecordJetpackUse();
            }
        }

        [HarmonyPatch(typeof(JetpackItem), "DeactivateJetpack")]
        private static class JetpackDeactivationPatch
        {
            private static void Prefix(
                bool ___jetpackActivated,
                PlayerControllerB ___previousPlayerHeldBy)
            {
                var player = GameNetworkManager.Instance
                    ?.localPlayerController;

                if (player == null ||
                    ___previousPlayerHeldBy != player ||
                    !___jetpackActivated)
                    return;

                KillTracker.RecordJetpackUse();
            }
        }

        [HarmonyPatch(typeof(CentipedeAI), nameof(CentipedeAI.HitEnemy))]
        private static class CentipedeHitPatch
        {
            private static void Prefix(
                CentipedeAI __instance,
                PlayerControllerB playerWhoHit,
                int force,
                bool ___inDroppingOffPlayerAnim)
            {
                var localPlayer = GameNetworkManager.Instance
                    ?.localPlayerController;

                var victim = __instance.clingingToPlayer;

                if (localPlayer == null ||
                    playerWhoHit != localPlayer ||
                    __instance.isEnemyDead ||
                    __instance.currentBehaviourStateIndex != 3 ||
                    ___inDroppingOffPlayerAnim ||
                    force <= 0 ||
                    victim == null ||
                    victim == localPlayer ||
                    victim.isPlayerDead)
                    return;

                PendingRescues[__instance] = (victim, Time.time);
            }
        }

        [HarmonyPatch(typeof(CentipedeAI), "StopClingingToPlayer")]
        private static class CentipedeReleasePatch
        {
            private static void Postfix(
                CentipedeAI __instance,
                bool playerDead)
            {
                if (!PendingRescues.TryGetValue(
                    __instance, out var rescue))
                    return;

                PendingRescues.Remove(__instance);

                if (playerDead ||
                    rescue.victim == null ||
                    rescue.victim.isPlayerDead ||
                    Time.time - rescue.hitTime > 3f)
                    return;

                AchievementManager.Unlock("kill_ange_guardien");
            }
        }

        [HarmonyPatch(typeof(CentipedeAI), nameof(CentipedeAI.OnDestroy))]
        private static class CentipedeCleanupPatch
        {
            private static void Prefix(CentipedeAI __instance)
            {
                PendingRescues.Remove(__instance);
            }
        }

        [HarmonyPatch(
    typeof(FlowermanAI),
    nameof(FlowermanAI.LookAtFlowermanTrigger))]
        private static class BrackenLookPatch
        {
            private static void Postfix(
                FlowermanAI __instance,
                int playerObj)
            {
                if (__instance.isEnemyDead ||
                    __instance.currentBehaviourStateIndex == 2)
                    return;

                BrackenProvocations[__instance] =
                    (playerObj, Time.time);
            }
        }

        [HarmonyPatch(
            typeof(FlowermanAI),
            nameof(FlowermanAI.EnterAngerModeClientRpc))]
        private static class BrackenAngerPatch
        {
            private static void Postfix(FlowermanAI __instance)
            {
                if (__instance.currentBehaviourStateIndex != 2)
                    return;

                if (!BrackenProvocations.TryGetValue(
                    __instance, out var provocation))
                    return;

                BrackenProvocations.Remove(__instance);

                var player = GameNetworkManager.Instance
                    ?.localPlayerController;

                if (player == null ||
                    player.isPlayerDead ||
                    provocation.playerId != (int)player.playerClientId ||
                    Time.time - provocation.time > 3f)
                    return;

                AchievementManager.Unlock("kill_baisse_les_yeux");

                LethalLegendsPlugin.Log.LogInfo(
                    "[KILL][BRACKEN] Local player provoked anger");
            }
        }

        [HarmonyPatch(typeof(FlowermanAI), nameof(FlowermanAI.KillEnemy))]
        private static class BrackenCleanupPatch
        {
            private static void Postfix(FlowermanAI __instance)
            {
                BrackenProvocations.Remove(__instance);
            }
        }

        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.DamagePlayerFromOtherClientClientRpc))]
        private static class FriendlyDamagePatch
        {
            private static void Postfix(
                PlayerControllerB __instance,
                int damageAmount,
                int playerWhoHit)
            {
                var localPlayer = GameNetworkManager.Instance
                    ?.localPlayerController;

                if (localPlayer == null ||
                    __instance == localPlayer ||
                    __instance.isPlayerDead ||
                    damageAmount <= 0)
                    return;

                if (playerWhoHit != (int)localPlayer.playerClientId)
                {
                    PendingFriendlyKills.Remove(__instance);
                    return;
                }

                PendingFriendlyKills[__instance] = Time.time;
            }
        }

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayerClientRpc")]
        private static class FriendlyKillPatch
        {
            private static void Prefix(
                int playerId,
                int causeOfDeath,
                out PlayerControllerB? __state)
            {
                __state = null;

                var players = StartOfRound.Instance?.allPlayerScripts;

                if (players == null ||
                    playerId < 0 ||
                    playerId >= players.Length)
                    return;

                var victim = players[playerId];

                if (victim == null || victim.isPlayerDead)
                    return;

                if (!PendingFriendlyKills.TryGetValue(
                    victim, out float hitTime))
                    return;

                PendingFriendlyKills.Remove(victim);

                if (causeOfDeath != (int)CauseOfDeath.Bludgeoning ||
                    Time.time - hitTime > 3f)
                    return;

                __state = victim;
            }

            private static void Postfix(PlayerControllerB? __state)
            {
                if (__state == null || !__state.isPlayerDead)
                    return;

                AchievementManager.Unlock("kill_0_iq");

                LethalLegendsPlugin.Log.LogInfo(
                    $"[KILL][FRIENDLY] Victim={__state.playerUsername}");
            }
        }

    }
}