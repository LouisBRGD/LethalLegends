using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapDeliveryTracker
    {
        private static bool tookDamageDuringDay;

        public static void ResetDay()
        {
            tookDamageDuringDay = false;
        }

        public static void RecordDamage()
        {
            tookDamageDuringDay = true;
        }

        public static void RecordDeath()
        {
            tookDamageDuringDay = true;

            AchievementProgressManager.ResetCounter(
                ProgressKeys.ScrapValueWithoutDeath
            );
        }

        public static void RecordDelivery(int health)
        {
            if (!tookDamageDuringDay)
                AchievementManager.Unlock("scrap_houdini");

            if (health > 0 && health < 20)
                AchievementManager.Unlock("scrap_miracule");
        }

        public static void CommitDay(
            long value,
            bool survivedDay)
        {
            if (value <= 0)
                return;

            RecordTotalValue(value);
            RecordDailyValue(value);

            if (survivedDay)
            {
                RecordSurvivalValue(value);

                if (!tookDamageDuringDay && value >= 500)
                    AchievementManager.Unlock("scrap_james_bond");
            }
        }

        private static void RecordTotalValue(long value)
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalScrapValue,
                value
            );

            if (total >= 1000)
                AchievementManager.Unlock("scrap_salarie");

            if (total >= 10000)
                AchievementManager.Unlock("scrap_patron");

            if (total >= 100000)
                AchievementManager.Unlock("scrap_midas");
        }

        private static void RecordDailyValue(long value)
        {
            AchievementProgressManager.UpdateRecord(
                ProgressKeys.BestRoundScrapValue,
                value
            );

            if (value >= 200)
                AchievementManager.Unlock("scrap_businessman");

            if (value >= 500)
                AchievementManager.Unlock("scrap_la_casa_de_papel");

            if (value >= 1000)
                AchievementManager.Unlock("scrap_oceans_eleven");

            if (value >= 2000)
                AchievementManager.Unlock("scrap_tuxedo_winnie_the_pooh");
        }

        private static void RecordSurvivalValue(long value)
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.ScrapValueWithoutDeath,
                value
            );

            if (total >= 10000)
                AchievementManager.Unlock("scrap_the_immortal");
        }
    }
}