
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    public static class PlayerCombatDeathPatches
    {
        // ============================================================
        // SHARED HELPERS
        // ============================================================

        private static PlayerControllerB? LocalPlayer =>
            GameNetworkManager.Instance?.localPlayerController;

        private static void Unlock(string achievementId)
        {
            if (achievementId != "death_victime_du_groupe")
            {
                DeathResolver.ReportDeathType(achievementId);
            }

            AchievementManager.Unlock(achievementId);

            LethalLegendsPlugin.Log.LogInfo(
                $"Player combat death detected: {achievementId}"
            );
        }

        // ============================================================
        // SHOTGUN
        // Achievements: Passoire / Victime du groupe
        // ============================================================

        [HarmonyPatch(typeof(ShotgunItem), "ShootGun")]
        public static class ShotgunDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                ShotgunItem __instance,
                out (bool wasAlive, bool heldByTeammate) __state)
            {
                PlayerControllerB? player = LocalPlayer;

                __state = (
                    player != null &&
                    !player.isPlayerDead &&
                    !__instance.isHeldByEnemy,

                    __instance.isHeld &&
                    __instance.playerHeldBy != null &&
                    __instance.playerHeldBy != player
                );
            }

            [HarmonyPostfix]
            private static void Postfix(
                (bool wasAlive, bool heldByTeammate) __state)
            {
                PlayerControllerB? player = LocalPlayer;

                if (!__state.wasAlive ||
                    player == null ||
                    !player.isPlayerDead ||
                    player.causeOfDeath != CauseOfDeath.Gunshots)
                {
                    return;
                }

                Unlock("death_passoire");

                if (__state.heldByTeammate)
                {
                    Unlock("death_victime_du_groupe");
                }
            }
        }

        // ============================================================
        // FRIENDLY FIRE - MELEE WEAPONS
        // Achievements: BONKED / Bavure policiere / Victime du groupe
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB),
            "DamagePlayerFromOtherClientClientRpc")]
        public static class FriendlyFireDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                int playerWhoHit,
                out (bool wasAlive, string? weaponName) __state)
            {
                __state = (false, null);

                if (__instance != LocalPlayer ||
                    __instance.isPlayerDead)
                {
                    return;
                }

                var players = StartOfRound.Instance?.allPlayerScripts;

                if (players == null ||
                    playerWhoHit < 0 ||
                    playerWhoHit >= players.Length)
                {
                    return;
                }

                PlayerControllerB attacker = players[playerWhoHit];

                if (attacker == null || attacker == __instance)
                    return;

                string? weaponName = attacker.currentlyHeldObjectServer?
                    .itemProperties?.itemName;

                __state = (true, weaponName);
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                (bool wasAlive, string? weaponName) __state)
            {
                if (!__state.wasAlive ||
                    !__instance.isPlayerDead ||
                    __instance.causeOfDeath != CauseOfDeath.Bludgeoning)
                {
                    return;
                }

                Unlock("death_victime_du_groupe");

                LethalLegendsPlugin.Log.LogInfo(
                    $"Friendly fire weapon: {__state.weaponName}"
                );

                switch (__state.weaponName)
                {
                    case "Shovel":
                        Unlock("death_bonked");
                        break;

                    case "Stop sign":
                        Unlock("death_bavure_policiere");
                        break;
                }
            }
        }
    }
}
