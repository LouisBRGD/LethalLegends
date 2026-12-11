using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;
using LethalLegends.Network;

namespace LethalLegends.Patches
{
    public static class ContextualKillPatches
    {
        // ====================================================
        // ROUND RESET
        // ====================================================

        [HarmonyPatch(typeof(StartOfRound), "openingDoorsSequence")]
        private static class RoundStartPatch
        {
            private static void Prefix()
            {
                KillResolver.ResetRound();
                KillTracker.ResetRound();
                EnemyCombatTracker.ResetRound();
                EnemyCombatNetworkSync.ResetRound();
                SpecialKillPatches.ResetRound();
            }
        }

        // ====================================================
        // DAMAGE STREAK RESET
        // ====================================================

        [HarmonyPatch(typeof(PlayerControllerB), "DamagePlayer")]
        private static class PlayerDamagePatch
        {
            private static void Prefix(
                PlayerControllerB __instance,
                out int __state)
            {
                __state = __instance.health;
            }

            private static void Postfix(
                PlayerControllerB __instance,
                int __state)
            {
                if (__instance != GameNetworkManager
                    .Instance?.localPlayerController)
                    return;

                if (__instance.health < __state)
                {
                    KillTracker.ResetDamageStreak();
                    ExplorationFacilityTracker.RecordDamage();
                    ScrapDeliveryTracker.RecordDamage();
                    LegendaryDayTracker.RecordDamage();
                }
            }
        }

        // ====================================================
        // DEATH STREAK RESET
        // ====================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        private static class PlayerDeathPatch
        {
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state = __instance.isPlayerDead;
            }

            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__instance != GameNetworkManager
                    .Instance?.localPlayerController)
                    return;

                if (!__state && __instance.isPlayerDead)
                {
                    ExplorationShipExitPatch.Reset();
                    KillTracker.ResetDamageStreak();
                    ExplorationRunTracker.RecordDeath();
                    ExplorationFacilityTracker.ResetVisit();
                    ExplorationDurationTracker.RecordDeath();
                    ExplorationEquipmentTracker.RecordDeath();
                    ExplorationScrapTracker.RecordDeath();
                    ExplorationCollectionTracker.RecordDeath();
                    ScrapDeliveryTracker.RecordDeath();
                    ScrapQuotaTracker.RecordDeath();
                    FunInverseSurvivalTracker.RecordDeath();
                    FunCompanyBellTracker.RecordDeath();
                    FunEmoteTracker.ResetDay();
                    FunTeamEmoteTracker.RecordDeath(__instance);
                    FunStealthTracker.ResetDay();
                    FunFlashlightTracker.Reset();
                    FunMaskTracker.Reset();
                    FunMissclickTracker.Reset();
                    LegendaryDayTracker.RecordDeath();
                    LegendaryQuotaTracker.RecordDeath();
                }
            }
        }

        // ====================================================
        // TEAMMATE DEATH ATTRIBUTION
        // ====================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayerClientRpc")]
        private static class TeammateKilledByEnemyPatch
        {
            private static void Prefix(
                int playerId,
                int causeOfDeath,
                out (PlayerControllerB? player,
                     EnemyAI? enemy) __state)
            {
                __state = default;

                if (causeOfDeath != (int)CauseOfDeath.Strangulation)
                    return;

                var players = StartOfRound.Instance?.allPlayerScripts;

                if (players == null ||
                    playerId < 0 ||
                    playerId >= players.Length)
                    return;

                var player = players[playerId];

                if (player == null ||
                    player.isPlayerDead ||
                    player == GameNetworkManager.Instance?.localPlayerController)
                    return;

                if (player.inAnimationWithEnemy is not FlowermanAI bracken)
                    return;

                __state = (player, bracken);
            }

            private static void Postfix(int playerId, (PlayerControllerB? player, EnemyAI? enemy) __state)
            {
                var players =
                    StartOfRound.Instance?.allPlayerScripts;

                if (players != null &&
                    playerId >= 0 &&
                    playerId < players.Length)
                {
                    var player = players[playerId];

                    if (player != null && player.isPlayerDead)
                    {
                        FunTeamEmoteTracker.RecordDeath(player);

                        LegendaryQuotaTracker.RecordDeath();
                    }
                }

                if (__state.player == null ||
                    __state.enemy == null ||
                    !__state.player.isPlayerDead)
                    return;

                EnemyCombatTracker.RecordTeammateDeath(
                    __state.enemy,
                    __state.player);
            }
        }
    }
}