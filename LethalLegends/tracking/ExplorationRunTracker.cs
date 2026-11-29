using System;
using System.Collections.Generic;
using LethalLegends.Achievements;
using System.Linq;

namespace LethalLegends.Tracking
{
    public static class ExplorationRunTracker
    {
        private static readonly HashSet<string> FreeMoons =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Experimentation",
                "Assurance",
                "Vow",
                "Offense",
                "March",
                "Adamance"
            };

        private static readonly HashSet<string> PaidMoons =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Rend",
                "Dine",
                "Titan",
                "Artifice",
                "Embrion"
            };

        private static readonly HashSet<string> RunMoons = new(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> RunFreeMoons = new(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> MoonsWithoutDeath = new(StringComparer.OrdinalIgnoreCase);
        private const string RunMoonsSaveKey = "LethalLegends_RunMoons";
        private const string MoonsWithoutDeathSaveKey = "LethalLegends_MoonsWithoutDeath";
        private static string? activeSaveFile;
        private static bool sessionInitialized;
        private const string EclipsedDaysSaveKey = "LethalLegends_EclipsedDaysWithoutDeath";
        private static long eclipsedDaysWithoutDeath;

        public static void RecordLanding(string moonName)
        {
            if (!sessionInitialized)
                InitializeSession();
            bool isFree = FreeMoons.Contains(moonName);
            bool isPaid = PaidMoons.Contains(moonName);

            if (!isFree && !isPaid)
                return;

            if (isPaid)
            {
                AchievementManager.Unlock(
                    "exploration_premium"
                );
            }

            bool changed = RunMoons.Add(moonName);

            if (isFree)
                changed |= RunFreeMoons.Add(moonName);

            changed |= MoonsWithoutDeath.Add(moonName);

            if (!changed)
                return;

            UpdateProgress();

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][RUN] " +
                $"Moons={RunMoons.Count}/11 | " +
                $"Free={RunFreeMoons.Count}/6 | " +
                $"WithoutDeath={MoonsWithoutDeath.Count}/11"
            );
        }

        private static void UpdateProgress()
        {
            AchievementProgressManager.SetCounter(
                ProgressKeys.RunUniqueMoonsCount,
                RunMoons.Count
            );

            AchievementProgressManager.SetCounter(
                ProgressKeys.RunFreeMoonsCount,
                RunFreeMoons.Count
            );

            AchievementProgressManager.SetCounter(
                ProgressKeys.MoonsWithoutDeathCount,
                MoonsWithoutDeath.Count
            );

            AchievementProgressManager.SetCounter(
                ProgressKeys.EclipsedDaysWithoutDeath,
                eclipsedDaysWithoutDeath
            );
        }

        private static void CheckAchievements()
        {
            if (RunMoons.Count >= 5)
                AchievementManager.Unlock(
                    "exploration_tour_du_monde"
                );

            if (RunFreeMoons.Count >= 6)
                AchievementManager.Unlock(
                    "exploration_sale_pauvre"
                );

            if (RunMoons.Count >= 11)
                AchievementManager.Unlock(
                    "exploration_vers_l_infini"
                );

            if (MoonsWithoutDeath.Count >= 3)
                AchievementManager.Unlock(
                    "exploration_quota_parfait"
                );

            if (MoonsWithoutDeath.Count >= 5)
                AchievementManager.Unlock(
                    "exploration_the_mandalorian"
                );

            if (MoonsWithoutDeath.Count >= 11)
                AchievementManager.Unlock(
                    "exploration_star_lord"
                );

            if (eclipsedDaysWithoutDeath >= 5)
            {
                AchievementManager.Unlock(
                    "exploration_eclipse_lord");
            }
        }

        public static void RecordDeath()
        {
            ExplorationWeatherTracker.RecordDeath();

            if (!sessionInitialized)
                return;

            MoonsWithoutDeath.Clear();
            eclipsedDaysWithoutDeath = 0;

            AchievementProgressManager.ResetCounter(
                ProgressKeys.MoonsWithoutDeathCount);

            AchievementProgressManager.ResetCounter(
                ProgressKeys.EclipsedDaysWithoutDeath);

            LethalLegendsPlugin.Log.LogDebug(
                "[EXPLORATION][RUN] Death streak reset");
        }

        public static void ResetRun()
        {
            if (!sessionInitialized)
                return;

            RunMoons.Clear();
            RunFreeMoons.Clear();
            MoonsWithoutDeath.Clear();
            eclipsedDaysWithoutDeath = 0;
            ExplorationWeatherTracker.ResetDay();

            UpdateProgress();
            SaveRun();

            LethalLegendsPlugin.Log.LogDebug(
                "[EXPLORATION][RUN] Run reset"
            );
        }

        public static void InitializeSession()
        {
            RunMoons.Clear();
            RunFreeMoons.Clear();
            MoonsWithoutDeath.Clear();
            eclipsedDaysWithoutDeath = 0;
            ExplorationWeatherTracker.ResetDay();

            activeSaveFile = null;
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
                    RunMoons.UnionWith(
                        ES3.Load<string[]>(
                            RunMoonsSaveKey,
                            activeSaveFile,
                            Array.Empty<string>()
                        )
                    );

                    MoonsWithoutDeath.UnionWith(
                        ES3.Load<string[]>(
                            MoonsWithoutDeathSaveKey,
                            activeSaveFile,
                            Array.Empty<string>()
                        )
                    );

                    eclipsedDaysWithoutDeath = ES3.Load<long>(
                        EclipsedDaysSaveKey,
                        activeSaveFile,
                        0L
                    );

                    foreach (string moon in RunMoons)
                    {
                        if (FreeMoons.Contains(moon))
                            RunFreeMoons.Add(moon);
                    }
                }
                catch (Exception ex)
                {
                    RunMoons.Clear();
                    RunFreeMoons.Clear();
                    MoonsWithoutDeath.Clear();
                    eclipsedDaysWithoutDeath = 0;

                    LethalLegendsPlugin.Log.LogWarning(
                        $"[EXPLORATION][RUN] Load failed: {ex.Message}"
                    );
                }
            }

            UpdateProgress();
            CheckAchievements();

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][RUN] Session initialized | " +
                $"Save={activeSaveFile ?? "Session only"} | " +
                $"Moons={RunMoons.Count}/11 | " +
                $"Free={RunFreeMoons.Count}/6 | " +
                $"WithoutDeath={MoonsWithoutDeath.Count}/11"
            );
        }

        public static void SaveRun()
        {
            if (!sessionInitialized || activeSaveFile == null)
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
                    RunMoonsSaveKey,
                    RunMoons.ToArray(),
                    activeSaveFile
                );

                ES3.Save(
                    MoonsWithoutDeathSaveKey,
                    MoonsWithoutDeath.ToArray(),
                    activeSaveFile
                );

                ES3.Save(
                    EclipsedDaysSaveKey,
                    eclipsedDaysWithoutDeath,
                    activeSaveFile
                );

                LethalLegendsPlugin.Log.LogDebug(
                    $"[EXPLORATION][RUN] Saved | " +
                    $"Moons={RunMoons.Count} | " +
                    $"WithoutDeath={MoonsWithoutDeath.Count}"
                );
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[EXPLORATION][RUN] Save failed: {ex.Message}"
                );
            }
        }

        public static void EndSession()
        {
            sessionInitialized = false;
            activeSaveFile = null;

            RunMoons.Clear();
            RunFreeMoons.Clear();
            MoonsWithoutDeath.Clear();
            eclipsedDaysWithoutDeath = 0;
            ExplorationWeatherTracker.ResetDay();

            UpdateProgress();
        }

        public static void CommitDay()
        {
            if (!sessionInitialized)
                return;

            ExplorationWeatherTracker.CommitDay();

            foreach (var moon in RunMoons)
            {
                ExplorationCollectionTracker.RecordVisitedMoon(moon);
            }

            CheckAchievements();
            SaveRun();

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][RUN] Day committed | " +
                $"Moons={RunMoons.Count}/11 | " +
                $"Free={RunFreeMoons.Count}/6 | " +
                $"WithoutDeath={MoonsWithoutDeath.Count}/11 | " +
                $"Eclipses={eclipsedDaysWithoutDeath}/5");
        }

        public static void RecordEclipseSurvived()
        {
            if (!sessionInitialized)
                return;

            eclipsedDaysWithoutDeath++;

            AchievementProgressManager.SetCounter(
                ProgressKeys.EclipsedDaysWithoutDeath,
                eclipsedDaysWithoutDeath);

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][RUN] " +
                $"Eclipses without death={eclipsedDaysWithoutDeath}/5");
        }
    }
}