using System;
using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapPickupTracker
    {
        private static readonly HashSet<ulong> PickedUpScrap = new();

        private static bool dayActive;

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            dayActive =
                level != null &&
                level.spawnEnemiesAndScrap &&
                level.planetHasTime;
        }

        public static void RecordPickup(GrabbableObject item)
        {
            if (!dayActive ||
                item == null ||
                !item.itemProperties.isScrap ||
                item.scrapPersistedThroughRounds)
                return;

            LegendaryDayTracker.RecordScrapPickup(item);

            if (!PickedUpScrap.Add(item.NetworkObjectId))
                return;

            RecordTotalPickup();
            RecordDailyPickup();
            CheckScrapValue(item.scrapValue);
            CheckScrapType(item.itemProperties.itemName);

            ScrapCollectionTracker.RecordPickup(item);
        }

        private static void RecordTotalPickup()
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalScrapPickedUp
            );

            if (total >= 1)
                AchievementManager.Unlock("scrap_debutant");

            if (total >= 100)
                AchievementManager.Unlock("scrap_goblin");

            if (total >= 1000)
                AchievementManager.Unlock("scrap_the_collector");
        }

        private static void RecordDailyPickup()
        {
            int count = PickedUpScrap.Count;

            AchievementProgressManager.UpdateRecord(
                ProgressKeys.BestDailyScrapPickup,
                count
            );

            if (count >= 10)
                AchievementManager.Unlock("scrap_ramasseur");

            if (count >= 20)
                AchievementManager.Unlock("scrap_pac_man");

            if (count >= 30)
                AchievementManager.Unlock("scrap_aspirateur_dyson");

            if (count >= 50)
                AchievementManager.Unlock("scrap_collectionneur");
        }

        private static void CheckScrapValue(int value)
        {
            if (value > 100)
                AchievementManager.Unlock("scrap_bonne_pioche");

            if (value > 150)
                AchievementManager.Unlock("scrap_ticket_gagnant");
        }

        private static void CheckScrapType(string itemName)
        {
            if (string.Equals(
                itemName,
                "Gold bar",
                StringComparison.OrdinalIgnoreCase))
            {
                AchievementManager.Unlock("scrap_gold_digger");
            }
            else if (string.Equals(
                itemName,
                "Cash register",
                StringComparison.OrdinalIgnoreCase))
            {
                AchievementManager.Unlock("scrap_carrefour");
            }
            else if (
                string.Equals(
                    itemName,
                    "Comedy",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    itemName,
                    "Tragedy",
                    StringComparison.OrdinalIgnoreCase))
            {
                AchievementManager.Unlock("scrap_maudit");
            }
        }

        public static void ResetDay()
        {
            PickedUpScrap.Clear();
            dayActive = false;
        }
    }
}