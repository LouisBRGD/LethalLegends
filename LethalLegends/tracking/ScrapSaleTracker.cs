using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapSaleTracker
    {
        private static readonly HashSet<ulong> PendingScrap = new();
        public static bool HasPendingScrap => PendingScrap.Count > 0;

        public static void RecordDeposit(GrabbableObject item)
        {
            if (item == null ||
                !item.itemProperties.isScrap)
                return;

            PendingScrap.Add(item.NetworkObjectId);
        }

        public static void RecordSale(
            GrabbableObject[] soldItems,
            float buyingRate)
        {
            if (PendingScrap.Count == 0)
                return;

            int soldCount = 0;
            long rawValue = 0;
            bool soldCheapItem = false;

            foreach (var item in soldItems)
            {
                if (item == null ||
                    !item.itemProperties.isScrap)
                    continue;

                if (!PendingScrap.Remove(item.NetworkObjectId))
                    continue;

                soldCount++;
                rawValue += System.Math.Max(0, item.scrapValue);

                if (item.scrapValue < 5)
                    soldCheapItem = true;
            }

            if (soldCount == 0)
                return;

            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalScrapSold,
                soldCount
            );

            if (total >= 1)
                AchievementManager.Unlock("scrap_smicard");

            if (total >= 100)
                AchievementManager.Unlock("scrap_le_bon_coin");

            if (total >= 1000)
                AchievementManager.Unlock("scrap_walter_white");

            if (soldCheapItem)
                AchievementManager.Unlock("scrap_radin");

            long saleValue = (long)(rawValue * buyingRate);

            if (saleValue > 500)
                AchievementManager.Unlock("scrap_dealer");
        }

        public static void Reset()
        {
            PendingScrap.Clear();
        }
    }
}