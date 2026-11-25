using System.Collections.Generic;
using System.Reflection;
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using UnityEngine;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    public static class EnvironmentalDeathPatches
    {
        // ============================================================
        // SHARED HELPERS
        // ============================================================

        private static PlayerControllerB? LocalPlayer =>
            GameNetworkManager.Instance?.localPlayerController;

        private static bool IsLocalPlayerAlive(PlayerControllerB player)
        {
            return player == LocalPlayer && !player.isPlayerDead;
        }

        private static void Unlock(string achievementId)
        {
            if (achievementId != "death_erreur_404")
            {
                int priority = achievementId == "death_aveugle"
                    ? DeathResolver.GenericPriority
                    : DeathResolver.SpecificPriority;

                DeathResolver.ReportDeathType(achievementId, priority);
            }

            AchievementManager.Unlock(achievementId);

            LethalLegendsPlugin.Log.LogInfo(
                $"Environmental death detected: {achievementId}"
            );
        }

        // ============================================================
        // FALL DAMAGE
        // Achievement: Aveugle
        // ============================================================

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
                if (__state &&
                    __instance.isPlayerDead &&
                    __instance.causeOfDeath == CauseOfDeath.Gravity)
                {
                    Unlock("death_aveugle");
                }
            }
        }

        // ============================================================
        // KILL TRIGGERS
        // Achievements: Myope / Colis piege
        // ============================================================

        [HarmonyPatch(typeof(KillLocalPlayer), "KillPlayer")]
        public static class KillTriggerDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                KillLocalPlayer __instance,
                PlayerControllerB playerWhoTriggered,
                out string? __state)
            {
                __state = null;

                if (!IsLocalPlayerAlive(playerWhoTriggered))
                    return;

                if (__instance.GetComponentInParent<ItemDropship>() != null)
                {
                    __state = "death_colis_piege";
                }
                else if (__instance.causeOfDeath == CauseOfDeath.Gravity)
                {
                    __state = "death_myope";
                }
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB playerWhoTriggered,
                string? __state)
            {
                if (__state != null && playerWhoTriggered.isPlayerDead)
                {
                    Unlock(__state);
                }
            }
        }

        // ============================================================
        // DROWNING & QUICKSAND
        // Achievements: Petit Gregory / Sarlacc
        // ============================================================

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
                else if (causeOfDeath == CauseOfDeath.Suffocation &&
                         __instance.isSinking)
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

        // ============================================================
        // EXPLOSIONS
        // Achievements: Macron Explosion / Claude Francois /
        // Kinder surprise / Buzz l'eclair / GTA VI / T-REX
        // ============================================================

        [HarmonyPatch(typeof(Landmine), "SpawnExplosion")]
        public static class ExplosionDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                float killRange,
                float physicsForce,
                out string? __state)
            {
                __state = null;

                PlayerControllerB? player = LocalPlayer;

                if (player == null || !IsLocalPlayerAlive(player))
                    return;

                if (killRange == 5.7f && physicsForce == 0f)
                {
                    __state = "death_macron_explosion";
                }
                else if (killRange == 2.4f && physicsForce == 0f)
                {
                    __state = "death_claude_francois";
                }
                else if (killRange == 0.5f && physicsForce == 45f)
                {
                    __state = "death_kinder_surprise";
                }
                else if (killRange == 5f && physicsForce == 0f)
                {
                    __state = "death_buzz_l_eclair";
                }
                else if (killRange == 6f && physicsForce == 200f)
                {
                    __state = "death_gta_vi";
                }
                else if (physicsForce == 50f)
                {
                    __state = "death_t_rex";
                }
            }

            [HarmonyPostfix]
            private static void Postfix(string? __state)
            {
                if (__state != null && LocalPlayer?.isPlayerDead == true)
                {
                    Unlock(__state);
                }
            }
        }

        // ============================================================
        // CRUISER
        // Achievement: GTA VI
        // ============================================================

        [HarmonyPatch(typeof(VehicleController))]
        public static class CruiserDeathPatch
        {
            [HarmonyTargetMethods]
            private static IEnumerable<MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(
                    typeof(VehicleController),
                    "DestroyCar"
                );

                yield return AccessTools.Method(
                    typeof(VehicleController),
                    "DamagePlayerInVehicle"
                );
            }

            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                PlayerControllerB? player = LocalPlayer;

                __state = player != null &&
                          IsLocalPlayerAlive(player);
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                if (__state && LocalPlayer?.isPlayerDead == true)
                {
                    Unlock("death_gta_vi");
                }
            }
        }

        // ============================================================
        // TURRET
        // Achievement: RATATATATA
        // ============================================================

        [HarmonyPatch(typeof(Turret), "Update")]
        public static class TurretDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                PlayerControllerB? player = LocalPlayer;

                __state = player != null &&
                          IsLocalPlayerAlive(player);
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

        // ============================================================
        // SPIKE TRAP
        // Achievement: Herisson
        // ============================================================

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

                __state = player != null &&
                          IsLocalPlayerAlive(player);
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

        // ============================================================
        // JETPACK
        // Achievement: Buzz l'eclair
        // ============================================================

        [HarmonyPatch(typeof(JetpackItem), "Update")]
        public static class JetpackDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                JetpackItem __instance,
                out PlayerControllerB? __state)
            {
                __state = null;

                PlayerControllerB? player = __instance.playerHeldBy;

                if (player == null ||
                    !IsLocalPlayerAlive(player) ||
                    !__instance.IsOwner ||
                    !player.jetpackControls ||
                    __instance.streamlineJetpack)
                {
                    return;
                }

                __state = player;
            }

            [HarmonyPostfix]
            private static void Postfix(PlayerControllerB? __state)
            {
                if (__state != null &&
                    __state.isPlayerDead &&
                    __state.causeOfDeath == CauseOfDeath.Gravity)
                {
                    Unlock("death_buzz_l_eclair");
                }
            }
        }

        // ============================================================
        // STUN GRENADE
        // Achievement: GRENADA
        // ============================================================

        [HarmonyPatch(typeof(StunGrenadeItem), "ExplodeStunGrenade")]
        public static class GrenadeDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                StunGrenadeItem __instance,
                out bool __state)
            {
                PlayerControllerB? player = LocalPlayer;

                __state =
                    player != null &&
                    IsLocalPlayerAlive(player) &&
                    !__instance.hasExploded &&
                    !__instance.spawnDamagingShockwave &&
                    __instance.isHeld &&
                    __instance.playerHeldBy == player;
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                if (__state &&
                    LocalPlayer?.isPlayerDead == true &&
                    LocalPlayer.causeOfDeath == CauseOfDeath.Blast)
                {
                    Unlock("death_grenada");
                }
            }
        }

        // ============================================================
        // INVERSE TELEPORTER TRACKING
        // Achievement: Erreur 404
        // ============================================================

        private static float lastInverseTeleportTime =
            float.NegativeInfinity;

        [HarmonyPatch(
            typeof(ShipTeleporter),
            "TeleportPlayerOutWithInverseTeleporter")]
        public static class InverseTeleportPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                ShipTeleporter __instance,
                int playerObj)
            {
                var players = StartOfRound.Instance?.allPlayerScripts;

                if (!__instance.isInverseTeleporter ||
                    players == null ||
                    playerObj < 0 ||
                    playerObj >= players.Length)
                {
                    return;
                }

                PlayerControllerB player = players[playerObj];

                if (player == null || !IsLocalPlayerAlive(player))
                {
                    return;
                }

                lastInverseTeleportTime = Time.realtimeSinceStartup;

                LethalLegendsPlugin.Log.LogInfo(
                    "[INVERSE TELEPORTER] Local player teleported"
                );
            }
        }

        // ============================================================
        // INVERSE TELEPORTER DEATH
        // Achievement: Erreur 404
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class InverseTeleportDeathPatch
        {
            private const float DeathThreshold = 5f;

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
                if (!__state || !__instance.isPlayerDead)
                {
                    return;
                }

                float elapsedTime =
                    Time.realtimeSinceStartup - lastInverseTeleportTime;

                lastInverseTeleportTime = float.NegativeInfinity;

                if (elapsedTime >= 0f &&
                    elapsedTime <= DeathThreshold)
                {
                    LethalLegendsPlugin.Log.LogInfo(
                        $"[INVERSE TELEPORTER] Death after {elapsedTime:F2}s"
                    );

                    Unlock("death_erreur_404");
                }
            }
        }
    }
}