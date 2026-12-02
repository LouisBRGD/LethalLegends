using System;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class LegendaryQuotaTracker
    {
        private const string AchievementId =
            "legendary_the_perfect_run";

        private const string SaveKey =
            "LethalLegends_LegendaryQuotaStreak";

        private const long RequiredQuotas = 3;

        private static string? activeSaveFile;
        private static bool sessionInitialized;
        private static bool quotaInvalidated;
        private static bool visitedAllowedMoon;
        private static long streak;

        public static void InitializeSession()
        {
            Clear();

            if (AchievementManager.IsUnlocked(AchievementId))
                return;

            sessionInitialized = true;

            var round = StartOfRound.Instance;
            var game = GameNetworkManager.Instance;

            if (round != null &&
                game != null &&
                round.IsHost &&
                !round.isChallengeFile &&
                !string.IsNullOrWhiteSpace(
                    game.currentSaveFileName))
            {
                activeSaveFile = game.currentSaveFileName;

                try
                {
                    var data = ES3.Load<long[]>(
                        SaveKey,
                        activeSaveFile,
                        new long[] { 0, 0, 0 });

                    if (data.Length != 3 ||
                        data[0] < 0 ||
                        (data[1] != 0 && data[1] != 1) ||
                        (data[2] != 0 && data[2] != 1))
                    {
                        throw new FormatException(
                            "Invalid legendary quota data.");
                    }

                    quotaInvalidated = data[1] == 1;
                    visitedAllowedMoon = data[2] == 1;

                    streak = quotaInvalidated
                        ? 0
                        : Math.Min(data[0], RequiredQuotas);
                }
                catch (Exception ex)
                {
                    streak = 0;
                    quotaInvalidated = false;
                    visitedAllowedMoon = false;
                    activeSaveFile = null;

                    LethalLegendsPlugin.Log.LogWarning(
                        $"[LEGENDARY][QUOTA] Load failed: {ex}");
                }
            }

            UpdateProgress();
            CheckAchievement();
        }

        public static void BeginDay(SelectableLevel level)
        {
            if (!sessionInitialized ||
                quotaInvalidated ||
                AchievementManager.IsUnlocked(AchievementId) ||
                level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap)
                return;

            string moon = MoonCatalog.Normalize(
                level.PlanetName);

            bool allowed =
                string.Equals(
                    moon, "Titan",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    moon, "Dine",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    moon, "Rend",
                    StringComparison.OrdinalIgnoreCase);

            if (!allowed)
            {
                InvalidateQuota();
                return;
            }

            if (!visitedAllowedMoon)
            {
                visitedAllowedMoon = true;
                SaveRun();
            }
        }

        public static void RecordDeath()
        {
            InvalidateQuota();
        }

        private static void InvalidateQuota()
        {
            if (!sessionInitialized ||
                quotaInvalidated ||
                AchievementManager.IsUnlocked(AchievementId))
                return;

            quotaInvalidated = true;
            streak = 0;

            UpdateProgress();
            SaveRun();
        }

        public static void RecordCompletedQuota()
        {
            if (!sessionInitialized ||
                AchievementManager.IsUnlocked(AchievementId))
                return;

            if (!quotaInvalidated && visitedAllowedMoon)
            {
                streak = Math.Min(
                    streak + 1,
                    RequiredQuotas);
            }
            else
            {
                streak = 0;
            }

            quotaInvalidated = false;
            visitedAllowedMoon = false;

            UpdateProgress();
            CheckAchievement();
            SaveRun();
        }

        private static void CheckAchievement()
        {
            if (streak >= RequiredQuotas)
                AchievementManager.Unlock(AchievementId);
        }

        private static void UpdateProgress()
        {
            if (AchievementManager.IsUnlocked(AchievementId))
                return;

            AchievementProgressManager.SetCounter(
                ProgressKeys.LegendaryPerfectRunStreak,
                streak);
        }

        private static void SaveRun()
        {
            if (!sessionInitialized ||
                string.IsNullOrWhiteSpace(activeSaveFile))
                return;

            var round = StartOfRound.Instance;
            var game = GameNetworkManager.Instance;

            if (round == null ||
                game == null ||
                !round.IsHost ||
                game.currentSaveFileName != activeSaveFile)
                return;

            try
            {
                ES3.Save(
                    SaveKey,
                    new long[]
                    {
                        streak,
                        quotaInvalidated ? 1L : 0L,
                        visitedAllowedMoon ? 1L : 0L
                    },
                    activeSaveFile);
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[LEGENDARY][QUOTA] Save failed: {ex}");
            }
        }

        public static void ResetRun()
        {
            if (!sessionInitialized)
                return;

            streak = 0;
            quotaInvalidated = false;
            visitedAllowedMoon = false;

            UpdateProgress();
            SaveRun();
        }

        public static void EndSession()
        {
            Clear();
            UpdateProgress();
        }

        private static void Clear()
        {
            streak = 0;
            quotaInvalidated = false;
            visitedAllowedMoon = false;
            sessionInitialized = false;
            activeSaveFile = null;
        }
    }
}