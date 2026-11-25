
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Patches
{
    public static class ContextualDeathPatches
    {
        // ============================================================
        // SHARED HELPERS
        // ============================================================

        private static PlayerControllerB? LocalPlayer =>
            GameNetworkManager.Instance?.localPlayerController;

        private static void Unlock(string achievementId)
        {
            AchievementManager.Unlock(achievementId);
            LethalLegendsPlugin.Log.LogInfo(
                $"Contextual death detected: {achievementId}");
        }

        // ============================================================
        // ROUND TRACKING
        // ============================================================

        private static bool hasBroughtScrapThisRound;
        private static bool roundStarted;
        private static float lastDeathTime = -1f;

        private static float lastTeammateDamageTime =
            float.NegativeInfinity;

        private static float lastRescueHitTime =
            float.NegativeInfinity;

        [HarmonyPatch(typeof(StartOfRound), "openingDoorsSequence")]
        public static class RoundStartPatch
        {
            [HarmonyPrefix]
            private static void Prefix()
            {
                hasBroughtScrapThisRound = false;
                roundStarted = true;
                lastDeathTime = -1f;

                lastTeammateDamageTime = float.NegativeInfinity;
                lastRescueHitTime = float.NegativeInfinity;

                LethalLegendsPlugin.Log.LogInfo(
                    "[ROUND] Contextual tracking reset");
            }
        }

        // ============================================================
        // LAST SURVIVOR
        // Achievement: Solo leveling
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class LastSurvivorDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state =
                    __instance == LocalPlayer &&
                    !__instance.isPlayerDead &&
                    StartOfRound.Instance?.livingPlayers == 1;
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__state && __instance.isPlayerDead)
                    Unlock("death_solo_leveling");
            }
        }

        // ============================================================
        // SCRAP DELIVERY
        // Achievement: inutile
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "SetItemInElevator")]
        public static class ScrapDeliveryPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                bool droppedInShipRoom,
                GrabbableObject gObject)
            {
                if (!roundStarted ||
                    __instance != LocalPlayer ||
                    __instance.isPlayerDead ||
                    gObject == null ||
                    !gObject.itemProperties.isScrap ||
                    gObject.scrapPersistedThroughRounds ||
                    gObject.isInShipRoom ||
                    !droppedInShipRoom)
                    return;

                hasBroughtScrapThisRound = true;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[SCRAP] Delivered: {gObject.itemProperties.itemName}");
            }
        }

        // ============================================================
        // NO SCRAP DELIVERED
        // Achievement: inutile
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class NoScrapDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state =
                    roundStarted &&
                    __instance == LocalPlayer &&
                    !__instance.isPlayerDead &&
                    StartOfRound.Instance?.inShipPhase == false &&
                    !hasBroughtScrapThisRound;
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__state && __instance.isPlayerDead)
                    Unlock("death_inutile");
            }
        }

        // ============================================================
        // INVENTORY DEATH
        // Achievements: Chronopost / Picsou /
        // Braquage rate / Krach boursier
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class InventoryDeathPatch
        {
            private const int ValuableItemThreshold = 100;
            private const int RobberyThreshold = 400;
            private const int MarketCrashThreshold = 620;

            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out (
                    bool wasAlive,
                    bool inventoryFull,
                    int heldScrapValue,
                    int totalScrapValue
                ) __state)
            {
                __state = (false, false, 0, 0);

                if (__instance != LocalPlayer ||
                    __instance.isPlayerDead ||
                    __instance.ItemSlots == null)
                    return;

                int occupiedSlots = 0;
                int totalScrapValue = 0;
                int heldScrapValue = 0;

                foreach (GrabbableObject item in __instance.ItemSlots)
                {
                    if (item == null)
                        continue;

                    occupiedSlots++;

                    if (item.itemProperties.isScrap)
                        totalScrapValue += item.scrapValue;
                }

                GrabbableObject? heldItem =
                    __instance.currentlyHeldObjectServer;

                if (heldItem != null &&
                    heldItem.itemProperties.isScrap)
                {
                    heldScrapValue = heldItem.scrapValue;
                }

                bool inventoryFull =
                    __instance.ItemSlots.Length > 0 &&
                    occupiedSlots == __instance.ItemSlots.Length;

                __state = (
                    true,
                    inventoryFull,
                    heldScrapValue,
                    totalScrapValue);
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                (
                    bool wasAlive,
                    bool inventoryFull,
                    int heldScrapValue,
                    int totalScrapValue
                ) __state)
            {
                if (!__state.wasAlive || !__instance.isPlayerDead)
                    return;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[INVENTORY DEATH] " +
                    $"Full: {__state.inventoryFull} | " +
                    $"Held scrap: {__state.heldScrapValue} | " +
                    $"Total scrap: {__state.totalScrapValue}");

                if (__state.inventoryFull)
                    Unlock("death_chronopost");

                if (__state.heldScrapValue >= ValuableItemThreshold)
                    Unlock("death_picsou");

                if (__state.totalScrapValue >= RobberyThreshold)
                    Unlock("death_braquage_rate");

                if (__state.totalScrapValue >= MarketCrashThreshold)
                    Unlock("death_krach_boursier");
            }
        }

        // ============================================================
        // TIMED & POSITIONAL DEATHS
        // Achievements: Speedrun Any % Death /
        // Mort-ne / Photo Finish
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class TimedDeathPatch
        {
            private const float SpeedrunThreshold = 60f;
            private const float NewbornThreshold = 30f;
            private const float ShipDistanceThreshold = 5f;

            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out (
                    bool wasAlive,
                    float roundTime,
                    float shipDistance,
                    float deathTime
                ) __state)
            {
                __state = (false, 0f, float.PositiveInfinity, 0f);

                StartOfRound? round = StartOfRound.Instance;

                if (__instance != LocalPlayer ||
                    __instance.isPlayerDead ||
                    !roundStarted ||
                    round == null ||
                    round.inShipPhase ||
                    round.shipIsLeaving)
                    return;

                float shipDistance = float.PositiveInfinity;

                if (round.shipBounds != null)
                {
                    Vector3 playerPosition =
                        __instance.transform.position;

                    Vector3 closestPoint =
                        round.shipBounds.ClosestPoint(playerPosition);

                    shipDistance =
                        Vector3.Distance(playerPosition, closestPoint);
                }

                __state = (
                    true,
                    round.timeSinceRoundStarted,
                    shipDistance,
                    Time.realtimeSinceStartup);
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                (
                    bool wasAlive,
                    float roundTime,
                    float shipDistance,
                    float deathTime
                ) __state)
            {
                if (!__state.wasAlive || !__instance.isPlayerDead)
                    return;

                lastDeathTime = __state.deathTime;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[TIMED DEATH] " +
                    $"Round time: {__state.roundTime:F2}s | " +
                    $"Ship distance: {__state.shipDistance:F2}m");

                if (__state.roundTime <= SpeedrunThreshold)
                    Unlock("death_speedrun_any_death");

                if (__state.roundTime <= NewbornThreshold)
                    Unlock("death_mort_ne");

                if (__state.shipDistance <= ShipDistanceThreshold)
                    Unlock("death_photo_finish");
            }
        }

        // ============================================================
        // SHIP DEPARTURE
        // Achievement: Ryanair
        // ============================================================

        [HarmonyPatch(typeof(StartOfRound), "ShipLeave")]
        public static class ShipDepartureDeathPatch
        {
            private const float DepartureDeathThreshold = 30f;

            [HarmonyPostfix]
            private static void Postfix(StartOfRound __instance)
            {
                if (!roundStarted ||
                    lastDeathTime < 0f ||
                    LocalPlayer?.isPlayerDead != true)
                    return;

                float elapsedTime =
                    __instance.timeWhenShipStartedLeaving -
                    lastDeathTime;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[DEPARTURE] Death before departure: " +
                    $"{elapsedTime:F2}s");

                if (elapsedTime >= 0f &&
                    elapsedTime <= DepartureDeathThreshold)
                {
                    Unlock("death_ryanair");
                }

                lastDeathTime = -1f;
            }
        }

        // ============================================================
        // ABANDONED BY TEAM
        // Achievement: Orphelin
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class AbandonedDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state = false;

                StartOfRound? round = StartOfRound.Instance;

                if (__instance != LocalPlayer ||
                    __instance.isPlayerDead ||
                    !roundStarted ||
                    round == null ||
                    !round.shipIsLeaving ||
                    round.shipLeftAutomatically ||
                    __instance.isInHangarShipRoom ||
                    __instance.isInElevator)
                    return;

                foreach (PlayerControllerB teammate in round.allPlayerScripts)
                {
                    if (teammate == null ||
                        teammate == __instance ||
                        !teammate.isPlayerControlled ||
                        teammate.isPlayerDead)
                        continue;

                    if (teammate.isInHangarShipRoom ||
                        teammate.isInElevator)
                    {
                        __state = true;
                        break;
                    }
                }
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__state && __instance.isPlayerDead)
                {
                    LethalLegendsPlugin.Log.LogInfo(
                        "[ABANDONED] Left behind by teammates");

                    Unlock("death_orphelin");
                }
            }
        }

        // ============================================================
        // CARRYING A DEAD BODY
        // Achievement: Croque-mort
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class CorpseCarrierDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state =
                    __instance == LocalPlayer &&
                    !__instance.isPlayerDead &&
                    __instance.currentlyHeldObjectServer
                        is RagdollGrabbableObject;
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__state && __instance.isPlayerDead)
                {
                    LethalLegendsPlugin.Log.LogInfo(
                        "[CORPSE CARRIER] Died while carrying a body");

                    Unlock("death_croque_mort");
                }
            }
        }

        // ============================================================
        // TEAMMATE DAMAGE TRACKING
        // Achievement: Jesus Christ
        // ============================================================

        private const float RescueTimeThreshold = 10f;

        [HarmonyPatch(typeof(PlayerControllerB), "DamageOnOtherClients")]
        public static class TeammateDamagePatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out int __state)
            {
                __state = __instance.health;
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                int damageNumber,
                int __state)
            {
                if (!roundStarted ||
                    LocalPlayer == null ||
                    LocalPlayer.isPlayerDead ||
                    __instance == LocalPlayer ||
                    !__instance.isPlayerControlled ||
                    damageNumber <= 0 ||
                    __instance.health >= __state)
                    return;

                lastTeammateDamageTime =
                    Time.realtimeSinceStartup;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[RESCUE] Teammate damaged: " +
                    $"{__instance.playerUsername} | " +
                    $"Damage: {damageNumber}");
            }
        }

        // ============================================================
        // ENEMY DAMAGE TRACKING
        // Achievement: Jesus Christ
        // ============================================================

        [HarmonyPatch(typeof(EnemyAI), "HitEnemyOnLocalClient")]
        public static class RescueEnemyHitPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                EnemyAI __instance,
                int force,
                PlayerControllerB playerWhoHit,
                out (
                    bool validHit,
                    int previousHealth,
                    float teammateDamageTime
                ) __state)
            {
                __state = (false, 0, float.NegativeInfinity);

                if (!roundStarted ||
                    LocalPlayer == null ||
                    LocalPlayer.isPlayerDead ||
                    playerWhoHit != LocalPlayer ||
                    __instance.isEnemyDead ||
                    force <= 0)
                    return;

                __state = (
                    true,
                    __instance.enemyHP,
                    lastTeammateDamageTime);
            }

            [HarmonyPostfix]
            private static void Postfix(
                EnemyAI __instance,
                (
                    bool validHit,
                    int previousHealth,
                    float teammateDamageTime
                ) __state)
            {
                if (!__state.validHit)
                    return;

                if (__instance.enemyHP >= __state.previousHealth &&
                    !__instance.isEnemyDead)
                    return;

                float now = Time.realtimeSinceStartup;

                LethalLegendsPlugin.Log.LogInfo(
                    $"[RESCUE] Enemy damaged: " +
                    $"{__instance.enemyType.enemyName}");

                float elapsedTime =
                    now - __state.teammateDamageTime;

                if (elapsedTime >= 0f &&
                    elapsedTime <= RescueTimeThreshold)
                {
                    lastRescueHitTime = now;

                    LethalLegendsPlugin.Log.LogInfo(
                        $"[RESCUE] Rescue attempt detected");
                }
            }
        }

        // ============================================================
        // RESCUE DEATH
        // Achievement: Jesus Christ
        // ============================================================

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        public static class RescueDeathPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB __instance,
                out bool __state)
            {
                __state = false;

                if (__instance != LocalPlayer ||
                    __instance.isPlayerDead ||
                    !roundStarted)
                    return;

                float now = Time.realtimeSinceStartup;

                float timeSinceTeammateDamage =
                    now - lastTeammateDamageTime;

                float timeSinceRescueHit =
                    now - lastRescueHitTime;

                __state =
                    timeSinceTeammateDamage >= 0f &&
                    timeSinceTeammateDamage <= RescueTimeThreshold &&
                    timeSinceRescueHit >= 0f &&
                    timeSinceRescueHit <= RescueTimeThreshold &&
                    lastRescueHitTime >= lastTeammateDamageTime;
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB __instance,
                bool __state)
            {
                if (__instance != LocalPlayer ||
                    !__instance.isPlayerDead)
                    return;

                if (__state)
                {
                    LethalLegendsPlugin.Log.LogInfo(
                        "[RESCUE] Died during rescue attempt");

                    Unlock("death_jesus_christ");
                }

                lastTeammateDamageTime = float.NegativeInfinity;
                lastRescueHitTime = float.NegativeInfinity;
            }
        }
    }
}
