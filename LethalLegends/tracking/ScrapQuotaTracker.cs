using System;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapQuotaTracker
    {
        private const string SaveKey =
            "LethalLegends_ScrapQuotaStreak";

        private static string? activeSaveFile;
        private static bool sessionInitialized;
        private static bool diedDuringQuota;
        private static long streak;

        public static void InitializeSession()
        {
            Clear();

            sessionInitialized = true;

            var round = StartOfRound.Instance;
            var game = GameNetworkManager.Instance;

            if (round != null &&
                game != null &&
                round.IsHost &&
                !round.isChallengeFile &&
                !string.IsNullOrWhiteSpace(game.currentSaveFileName))
            {
                activeSaveFile = game.currentSaveFileName;

                try
                {
                    var data = ES3.Load<long[]>(
                        SaveKey,
                        activeSaveFile,
                        new long[] { 0, 0 }
                    );

                    if (data.Length != 2 ||
                        data[0] < 0 ||
                        (data[1] != 0 && data[1] != 1))
                    {
                        throw new FormatException(
                            "Invalid quota streak save data."
                        );
                    }

                    diedDuringQuota = data[1] == 1;
                    streak = diedDuringQuota ? 0 : data[0];
                }
                catch (Exception ex)
                {
                    streak = 0;
                    diedDuringQuota = false;
                    activeSaveFile = null;

                    LethalLegendsPlugin.Log.LogWarning(
                        $"[SCRAP][QUOTA] Load failed: {ex}"
                    );
                }
            }

            UpdateProgress();
            CheckStreakAchievements();
        }

        public static void RecordCompletedQuota()
        {
            if (!sessionInitialized)
                return;
            LegendaryQuotaTracker.RecordCompletedQuota();
            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalCompletedQuotas
            );

            if (total >= 1)
                AchievementManager.Unlock("scrap_stagiaire");

            if (total >= 5)
                AchievementManager.Unlock("scrap_cdi");

            if (total >= 20)
                AchievementManager.Unlock("scrap_ceo");

            if (!diedDuringQuota)
            {
                if (streak < long.MaxValue)
                    streak++;
            }
            else
            {
                streak = 0;
            }

            diedDuringQuota = false;

            UpdateProgress();
            CheckStreakAchievements();
            SaveRun();
        }

        public static void RecordDeath()
        {
            if (!sessionInitialized || diedDuringQuota)
                return;

            diedDuringQuota = true;
            streak = 0;

            UpdateProgress();
            SaveRun();
        }

        private static void UpdateProgress()
        {
            AchievementProgressManager.SetCounter(
                ProgressKeys.QuotasWithoutDeath,
                streak
            );
        }

        private static void CheckStreakAchievements()
        {
            if (streak >= 5)
                AchievementManager.Unlock("scrap_plot_armor");

            if (streak >= 10)
                AchievementManager.Unlock("scrap_pro_player");
        }

        public static void CheckQuotaTarget(int quota)
        {
            if (quota >= 1000)
                AchievementManager.Unlock("scrap_employe_du_mois");
        }

        public static void CheckQuotaFulfillment(
            int quota,
            int fulfilled)
        {
            if (quota <= 0)
                return;

            if (fulfilled > (long)quota * 2)
                AchievementManager.Unlock("scrap_no_limit");

            if (fulfilled > (long)quota * 5)
                AchievementManager.Unlock("scrap_sans_limites");

            if (fulfilled > (long)quota * 10)
                AchievementManager.Unlock("scrap_overkill");
        }

        public static void CheckExactQuota(int quota, int fulfilled)
        {
            if (quota > 0 && fulfilled == quota)
                AchievementManager.Unlock("scrap_mathematicien");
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
                        diedDuringQuota ? 1L : 0L
                    },
                    activeSaveFile
                );
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[SCRAP][QUOTA] Save failed: {ex}"
                );
            }
        }

        public static void ResetRun()
        {
            if (!sessionInitialized)
                return;

            streak = 0;
            diedDuringQuota = false;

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
            diedDuringQuota = false;
            activeSaveFile = null;
            sessionInitialized = false;
        }
    }
}