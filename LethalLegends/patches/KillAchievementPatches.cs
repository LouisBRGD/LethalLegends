using System;
using System.Collections.Generic;
using System.Reflection;
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;
using UnityEngine;

namespace LethalLegends.Patches
{
    public static class KillAchievementPatches
    {
        // ============================================================
        // GENERIC ENEMY HIT TRACKING
        // Registers the attacker during hit execution
        // ============================================================

        [HarmonyPatch]
        private static class EnemyHitPatch
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                foreach (var type in typeof(EnemyAI).Assembly.GetTypes())
                {
                    if (!type.IsSubclassOf(typeof(EnemyAI)))
                        continue;

                    var method = type.GetMethod(
                        nameof(EnemyAI.HitEnemy),
                        BindingFlags.Instance |
                        BindingFlags.Public |
                        BindingFlags.NonPublic |
                        BindingFlags.DeclaredOnly,
                        null,
                        new[]
                        {
                            typeof(int),
                            typeof(PlayerControllerB),
                            typeof(bool),
                            typeof(int)
                        },
                        null);

                    if (method != null && !method.IsAbstract)
                        yield return method;
                }
            }

            private static void Prefix(
                EnemyAI __instance,
                PlayerControllerB playerWhoHit,
                int hitID,
                out bool __state)
            {
                if (playerWhoHit != null && playerWhoHit == GameNetworkManager.Instance?.localPlayerController)
                {
                    LegendaryDayTracker.RecordWeaponUse();
                }
                FunStealthTracker.RecordAttack(
                    __instance,
                    playerWhoHit);

                __state = KillResolver.BeginHit(
                    __instance,
                    playerWhoHit,
                    hitID);
            }

            private static Exception? Finalizer(
                EnemyAI __instance,
                bool __state,
                Exception? __exception)
            {
                if (__state)
                {
                    try
                    {
                        KillResolver.ConfirmKill(__instance);
                    }
                    finally
                    {
                        KillResolver.EndHit(__instance);
                    }
                }

                return __exception;
            }
        }

        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.HitEnemy), new Type[]
                {
                    typeof(int),
                    typeof(PlayerControllerB),
                    typeof(bool),
                    typeof(int)
                })]
        private static class EnemyBaseStealthHitPatch
        {
            private static void Prefix(
                EnemyAI __instance,
                PlayerControllerB playerWhoHit)
            {
                if (playerWhoHit != null && playerWhoHit == GameNetworkManager.Instance?.localPlayerController)
                {
                    LegendaryDayTracker.RecordWeaponUse();
                }
                FunStealthTracker.RecordAttack(
                    __instance,
                    playerWhoHit);
            }
        }
        // ============================================================
        // SHOTGUN
        // Achievements: Contr-uno / Sniper
        // ============================================================

        [HarmonyPatch(typeof(ShotgunItem),
            nameof(ShotgunItem.ShootGun))]
        private static class ShotgunKillPatch
        {
            private static void Prefix(
                ShotgunItem __instance,
                out (PlayerControllerB? attacker,
                     string weaponId) __state)
            {
                PlayerControllerB? attacker = null;

                if (__instance.isHeld &&
                    !__instance.isHeldByEnemy)
                {
                    attacker = __instance.playerHeldBy;
                }
                if (attacker != null &&
                    attacker ==
                    GameNetworkManager.Instance?.localPlayerController)
                {
                    LegendaryDayTracker.RecordWeaponUse();
                }
                __state = KillResolver.BeginWeaponContext(
                    attacker,
                    attacker != null
                        ? "shotgun"
                        : string.Empty
                );
            }

            private static Exception? Finalizer(
                (PlayerControllerB? attacker,
                 string weaponId) __state,
                Exception? __exception)
            {
                KillResolver.EndWeaponContext(__state);

                return __exception;
            }
        }

        // ============================================================
        // EASTER EGG
        // Achievement: Joyeuses Pâques
        // ============================================================

        [HarmonyPatch(typeof(StunGrenadeItem),
            "ExplodeStunGrenade")]
        private static class EasterEggKillPatch
        {
            private static void Prefix(
                StunGrenadeItem __instance,
                PlayerControllerB? ___playerThrownBy,
                out (PlayerControllerB? attacker,
                     string weaponId) __state)
            {
                PlayerControllerB? attacker = null;

                if (!__instance.hasExploded &&
                    __instance.spawnDamagingShockwave &&
                    __instance.explodeOnCollision)
                {
                    attacker = ___playerThrownBy;
                }

                __state = KillResolver.BeginWeaponContext(
                    attacker,
                    attacker != null
                        ? "easter_egg"
                        : string.Empty
                );
            }

            private static Exception? Finalizer(
                (PlayerControllerB? attacker,
                 string weaponId) __state,
                Exception? __exception)
            {
                KillResolver.EndWeaponContext(__state);

                return __exception;
            }
        }

        // ============================================================
        // ENEMY DEATH CONFIRMATION
        // Confirms an actual alive-to-dead transition
        // ============================================================

        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.KillEnemy))]
        private static class EnemyDeathPatch
        {
            private static void Prefix(
                EnemyAI __instance,
                out bool __state)
            {
                __state = !__instance.isEnemyDead;
            }

            private static void Postfix(
                EnemyAI __instance,
                bool __state)
            {
                if (!__state || !__instance.isEnemyDead)
                    return;

                KillResolver.ConfirmKill(__instance);
            }
        }

        // ============================================================
        // LANDMINE
        // ============================================================

        private static readonly Dictionary<Landmine, PlayerControllerB>
            MineAttackers = new();

        [HarmonyPatch]
        private static class LandmineHitPatch
        {
            private static MethodBase TargetMethod()
            {
                return AccessTools.Method(
                    typeof(Landmine),
                    "IHittable.Hit");
            }

            private static void Prefix(
                Landmine __instance,
                PlayerControllerB playerWhoHit)
            {
                if (__instance.hasExploded ||
                    playerWhoHit == null)
                    return;

                MineAttackers[__instance] = playerWhoHit;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[MINE][HIT] " +
                    $"Player={playerWhoHit.playerUsername}");
            }
        }

        [HarmonyPatch(typeof(Landmine), nameof(Landmine.Detonate))]
        private static class LandmineDetonatePatch
        {
            private static void Prefix(
                Landmine __instance,
                out (PlayerControllerB? attacker,
                     string weaponId) __state)
            {
                MineAttackers.TryGetValue(
                    __instance,
                    out var attacker);

                MineAttackers.Remove(__instance);

                __state = KillResolver.BeginWeaponContext(
                    attacker,
                    attacker != null
                        ? "landmine"
                        : string.Empty
                );

                LethalLegendsPlugin.Log.LogInfo(
                    $"[MINE][DETONATE] " +
                    $"Player={attacker?.playerUsername ?? "Unknown"}");
            }

            private static Exception? Finalizer(
                (PlayerControllerB? attacker,
                 string weaponId) __state,
                Exception? __exception)
            {
                KillResolver.EndWeaponContext(__state);

                return __exception;
            }
        }

        [HarmonyPatch(typeof(Landmine), nameof(Landmine.OnDestroy))]
        private static class LandmineCleanupPatch
        {
            private static void Prefix(Landmine __instance)
            {
                MineAttackers.Remove(__instance);
            }
        }

        [HarmonyPatch(typeof(Landmine), "OnTriggerExit")]
        private static class LandmineExitPatch
        {
            private static void Prefix(
                Landmine __instance,
                Collider other,
                bool ___mineActivated)
            {
                if (__instance.hasExploded || !___mineActivated)
                    return;

                if (!other.CompareTag("Player"))
                    return;

                var player = other.gameObject
                    .GetComponent<PlayerControllerB>();

                if (player == null ||
                    player.isPlayerDead ||
                    player != GameNetworkManager.Instance?.localPlayerController)
                    return;

                MineAttackers[__instance] = player;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[MINE][EXIT] Player={player.playerUsername}");
            }
        }
    }
}