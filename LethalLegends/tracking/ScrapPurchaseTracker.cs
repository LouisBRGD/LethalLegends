using System;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapPurchaseTracker
    {
        public static void RecordPurchase(
            int amount,
            int creditsSpent,
            string itemName)
        {
            if (amount <= 0)
                return;

            AchievementManager.Unlock(
                "scrap_premier_achat"
            );

            if (amount >= 10)
            {
                AchievementManager.Unlock(
                    "scrap_amazon_prime"
                );
            }

            if (string.Equals(
                    itemName,
                    "Flashlight",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    itemName,
                    "Pro-flashlight",
                    StringComparison.OrdinalIgnoreCase))
            {
                AchievementManager.Unlock(
                    "scrap_choix_eclaire"
                );
            }

            if (string.Equals(
                itemName,
                "Shovel",
                StringComparison.OrdinalIgnoreCase))
            {
                AchievementManager.Unlock(
                    "scrap_yorrick"
                );
            }

            RecordSpending(creditsSpent);
        }

        private static void RecordSpending(int creditsSpent)
        {
            if (creditsSpent <= 0)
                return;

            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalCreditsSpent,
                creditsSpent
            );

            if (total >= 100)
                AchievementManager.Unlock("scrap_client");

            if (total >= 1000)
                AchievementManager.Unlock("scrap_acheteur_compulsif");

            if (total >= 50000)
                AchievementManager.Unlock("scrap_loup_de_wall_street");

            if (creditsSpent >= 2000)
                AchievementManager.Unlock("scrap_black_friday");
        }
    }
}