using System;
using System.Collections.Generic;
using System.Linq;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationCollectionTracker
    {
        private const string SaveKey =
            "LethalLegends_ExplorationCollections";

        private static readonly HashSet<string> VanillaMoons =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Experimentation",
                "Assurance",
                "Vow",
                "Offense",
                "March",
                "Adamance",
                "Rend",
                "Dine",
                "Titan",
                "Artifice",
                "Embrion"
            };

        private static readonly HashSet<string> RunScrapMoons =
            new(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> ScrapMoonsWithoutDeath =
            new(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> RunVisitedMoons =
            new(StringComparer.OrdinalIgnoreCase);

        private static string? activeSaveFile;
        private static bool sessionInitialized;

        private static int completedQuotas;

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
                    var data = ES3.Load<string[]>(
                        SaveKey,
                        activeSaveFile,
                        Array.Empty<string>());

                    if (data.Length == 4)
                    {
                        LoadMoons(RunScrapMoons, data[0]);
                        LoadMoons(ScrapMoonsWithoutDeath, data[1]);
                        LoadMoons(RunVisitedMoons, data[2]);

                        int.TryParse(data[3], out completedQuotas);
                    }
                }
                catch (Exception ex)
                {
                    LethalLegendsPlugin.Log.LogWarning(
                        $"[EXPLORATION][COLLECTION] Load failed: {ex}");
                }
            }

            UpdateProgress();
            CheckAchievements();
        }

        private static void LoadMoons(
            HashSet<string> destination,
            string value)
        {
            foreach (var moon in value.Split(','))
            {
                if (VanillaMoons.Contains(moon))
                    destination.Add(moon);
            }
        }

        public static void RecordScrapMoon(string moon)
        {
            if (!sessionInitialized ||
                !VanillaMoons.Contains(moon))
                return;

            RunScrapMoons.Add(moon);
            ScrapMoonsWithoutDeath.Add(moon);

            UpdateProgress();
            CheckAchievements();
        }

        public static void RecordVisitedMoon(string moon)
        {
            if (!sessionInitialized ||
                !VanillaMoons.Contains(moon))
                return;

            RunVisitedMoons.Add(moon);
        }

        public static void RecordDeath()
        {
            if (!sessionInitialized)
                return;

            ScrapMoonsWithoutDeath.Clear();

            AchievementProgressManager.ResetCounter(
                ProgressKeys.ScrapMoonsWithoutDeath);
        }

        public static void RecordCompletedQuota(int fulfilledQuota)
        {
            if (!sessionInitialized ||
                fulfilledQuota <= completedQuotas)
                return;

            completedQuotas = fulfilledQuota;

            UpdateProgress();
            CheckAchievements();
            SaveRun();

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][COLLECTION] " +
                $"Quotas={completedQuotas}" +
                $" | Moons={RunVisitedMoons.Count}");
        }

        private static void UpdateProgress()
        {
            AchievementProgressManager.SetCounter(
                ProgressKeys.ScrapMoonsWithoutDeath,
                ScrapMoonsWithoutDeath.Count);

            AchievementProgressManager.SetCounter(
                ProgressKeys.RunScrapMoonsCount,
                RunScrapMoons.Count);

            AchievementProgressManager.SetCounter(
                ProgressKeys.RunCompletedQuotas,
                completedQuotas);
        }

        private static void CheckAchievements()
        {
            if (ScrapMoonsWithoutDeath.Count >= 3)
                AchievementManager.Unlock(
                    "exploration_lara_croft");

            if (RunScrapMoons.IsSupersetOf(VanillaMoons))
                AchievementManager.Unlock(
                    "exploration_galactic_collector");

            if (completedQuotas >= 10 &&
                RunVisitedMoons.Count >= 10)
                AchievementManager.Unlock(
                    "exploration_the_goat");
        }

        public static void CommitDay()
        {
            if (!sessionInitialized)
                return;

            UpdateProgress();
            CheckAchievements();
            SaveRun();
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
                    new[]
                    {
                        string.Join(",", RunScrapMoons),
                        string.Join(",", ScrapMoonsWithoutDeath),
                        string.Join(",", RunVisitedMoons),
                        completedQuotas.ToString()
                    },
                    activeSaveFile);
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[EXPLORATION][COLLECTION] Save failed: {ex}");
            }
        }

        public static void ResetRun()
        {
            RunScrapMoons.Clear();
            ScrapMoonsWithoutDeath.Clear();
            RunVisitedMoons.Clear();

            completedQuotas = 0;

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
            RunScrapMoons.Clear();
            ScrapMoonsWithoutDeath.Clear();
            RunVisitedMoons.Clear();

            completedQuotas = 0;
            activeSaveFile = null;
            sessionInitialized = false;
        }
    }
}