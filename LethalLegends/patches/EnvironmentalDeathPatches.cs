using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Patches
{
    public static class EnvironmentalDeathPatches
    {
        private static PlayerControllerB? LocalPlayer =>
            GameNetworkManager.Instance?.localPlayerController;

        private static bool IsLocalPlayerAlive(PlayerControllerB player)
        {
            return player == LocalPlayer && !player.isPlayerDead;
        }

        private static void Unlock(string achievementId)
        {
            AchievementManager.Unlock(achievementId);
            LethalLegendsPlugin.Log.LogInfo(
                $"Environmental death detected: {achievementId}"
            );
        }

        // ==========================================
        // FALL DAMAGE
        // ==========================================

        [HarmonyPatch(typeof(PlayerControllerB), "PlayerHitGroundEffects")]
        public static class FallDamagePatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state = IsLocalPlayerAlive(__instance);
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__state && __instance.isPlayerDead
                    && __instance.causeOfDeath == CauseOfDeath.Gravity)
                {
                    Unlock("death_aveugle");
                }
            }
        }

        // ==========================================
        // PIT
        // ==========================================

        [HarmonyPatch(typeof(KillLocalPlayer), "KillPlayer")]
        public static class PitDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB playerWhoTriggered,
                out bool __state)
            {
                __state = IsLocalPlayerAlive(playerWhoTriggered);
            }

            [HarmonyPostfix]
            private static void Postfix(
                KillLocalPlayer __instance,
                PlayerControllerB playerWhoTriggered,
                bool __state)
            {
                if (__state && playerWhoTriggered.isPlayerDead
                    && __instance.causeOfDeath == CauseOfDeath.Gravity)
                {
                    Unlock("death_myope");
                }
            }
        }

        // ==========================================
        // DROWNING & QUICKSAND
        // ==========================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class SuffocationDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                CauseOfDeath causeOfDeath,
                out string? __state)
            {
                __state = null;

                if (!IsLocalPlayerAlive(__instance))
                    return;

                if (causeOfDeath == CauseOfDeath.Drowning)
                {
                    __state = "death_petit_gregory";
                }
                else if (causeOfDeath == CauseOfDeath.Suffocation
                    && __instance.isSinking)
                {
                    __state = "death_sarlacc";
                }
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                string? __state)
            {
                if (__state != null && __instance.isPlayerDead)
                {
                    Unlock(__state);
                }
            }
        }

        // ==========================================
        // LANDMINE
        // ==========================================

        [HarmonyPatch(typeof(Landmine), "SpawnExplosion")]
        public static class LandmineDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                float killRange,
                float physicsForce,
                out bool __state)
            {
                __state = LocalPlayer != null
                    && IsLocalPlayerAlive(LocalPlayer)
                    && killRange == 5.7f
                    && physicsForce == 0f;
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                if (__state && LocalPlayer?.isPlayerDead == true)
                {
                    Unlock("death_macron_explosion");
                }
            }
        }

        // ==========================================
        // TURRET
        // ==========================================

        [HarmonyPatch(typeof(Turret), "Update")]
        public static class TurretDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = LocalPlayer != null
                    && IsLocalPlayerAlive(LocalPlayer);
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                if (__state && LocalPlayer?.isPlayerDead == true)
                {
                    Unlock("death_ratatatata");
                }
            }
        }

        // ==========================================
        // SPIKE TRAP
        // ==========================================

        [HarmonyPatch(typeof(SpikeRoofTrap), "OnTriggerStay")]
        public static class SpikeTrapDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                Collider other,
                out bool __state)
            {
                PlayerControllerB? player =
                    other.GetComponent<PlayerControllerB>();

                __state = player != null
                    && IsLocalPlayerAlive(player);
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                if (__state && LocalPlayer?.isPlayerDead == true)
                {
                    Unlock("death_herisson");
                }
            }
        }
    }
}