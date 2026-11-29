using System;
using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationScrapTracker
    {
        private static readonly Dictionary<ulong, GrabbableObject>
            deliveredScrap = new();

        private static string? currentMoon;

        private static bool dayActive;
        private static bool diedDuringDay;
        private static bool dayEnded;

        private static long deliveredValue;
        private static int deliveredCount;

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (level == null ||
                !level.spawnEnemiesAndScrap ||
                !level.planetHasTime)
                return;

            currentMoon = level.PlanetName
                .Trim()
                .TrimStart('0', '1', '2', '3', '4',
                           '5', '6', '7', '8', '9')
                .Trim();

            dayActive = true;
        }

        public static void RecordDelivery(GrabbableObject item)
        {
            if (!dayActive || dayEnded || item == null)
                return;

            if (!item.itemProperties.isScrap ||
                item.scrapPersistedThroughRounds)
                return;

            deliveredScrap[item.NetworkObjectId] = item;
        }

        public static void RecordRemoval(GrabbableObject item)
        {
            if (!dayActive || dayEnded || item == null)
                return;

            deliveredScrap.Remove(item.NetworkObjectId);
        }

        public static void RecordDeath()
        {
            if (dayActive)
                diedDuringDay = true;
        }

        public static void CaptureDayResult()
        {
            if (!dayActive || dayEnded)
                return;

            dayEnded = true;

            var player = GameNetworkManager
                .Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                diedDuringDay)
                return;

            foreach (var item in deliveredScrap.Values)
            {
                if (item == null || !item.isInShipRoom)
                    continue;

                deliveredCount++;
                deliveredValue += Math.Max(0, item.scrapValue);
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][SCRAP] Moon={currentMoon}" +
                $" | Count={deliveredCount}" +
                $" | Value={deliveredValue}");
        }

        public static void CommitDay()
        {
            if (!dayActive || !dayEnded)
                return;

            if (deliveredCount > 0 && currentMoon != null)
            {
                ExplorationCollectionTracker.RecordScrapMoon(
                    currentMoon);

                if (deliveredValue >= 500)
                {
                    if (string.Equals(
                        currentMoon,
                        "Titan",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        AchievementManager.Unlock(
                            "exploration_ackerman");
                    }

                    if (string.Equals(
                        currentMoon,
                        "Artifice",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        AchievementManager.Unlock(
                            "exploration_rambo");
                    }
                }
            }

            ResetDay();
        }

        public static void ResetDay()
        {
            deliveredScrap.Clear();

            currentMoon = null;

            dayActive = false;
            dayEnded = false;
            diedDuringDay = false;

            deliveredValue = 0;
            deliveredCount = 0;
        }
    }
}