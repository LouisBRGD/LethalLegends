
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class DeathTracker
    {
        // ============================================================
        // DEATH STATISTICS
        // ============================================================

        public static void RecordDeath(string deathType, bool isSpecific = true)
        {
            long totalDeaths = AchievementProgressManager.Increment(
                ProgressKeys.TotalDeaths
            );

            long deathsByType = AchievementProgressManager.Increment(
                ProgressKeys.DeathsByType(deathType)
            );

            long streak = isSpecific
                ? UpdateDeathStreak(deathType)
                : ResetDeathStreak();

            LethalLegendsPlugin.Log.LogInfo(
                $"[DEATH TRACKER] Type: {deathType}" +
                $" | Total: {totalDeaths}" +
                $" | Deaths by type: {deathsByType}" +
                $" | Streak: {streak}"
            );

            AchievementManager.Unlock("first_death");

            CheckAchievements(streak);
        }

        // ============================================================
        // CONSECUTIVE DEATHS
        // ============================================================

        private static long UpdateDeathStreak(string deathType)
        {
            string lastDeathType =
                AchievementProgressManager.GetValue(
                    ProgressKeys.LastDeathType
                );

            if (lastDeathType == deathType)
            {
                return AchievementProgressManager.Increment(
                    ProgressKeys.DeathStreak
                );
            }

            AchievementProgressManager.SetValue(
                ProgressKeys.LastDeathType,
                deathType
            );

            AchievementProgressManager.SetCounter(
                ProgressKeys.DeathStreak,
                1
            );

            return 1;
        }

        private static long ResetDeathStreak()
        {
            AchievementProgressManager.ResetCounter(
                ProgressKeys.DeathStreak
            );

            AchievementProgressManager.SetValue(
                ProgressKeys.LastDeathType,
                ""
            );

            return 0;
        }

        // ============================================================
        // ACHIEVEMENT CHECKS
        // Achievements: Jamais 2 sans 3 / Darwin Award
        // ============================================================

        private static void CheckAchievements(long streak)
        {
            if (streak >= 3)
            {
                AchievementManager.Unlock(
                    "death_jamais_2_sans_3"
                );
            }

            if (streak >= 10)
            {
                AchievementManager.Unlock(
                    "death_darwin_award"
                );
            }
        }
    }
}
