using System;
using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapCollectionTracker
    {
        private const string SaveKey =
            "LethalLegends_RunScrapCollection";

        private static readonly HashSet<string>
            LifetimeCollection = new(StringComparer.Ordinal);

        private static readonly HashSet<string>
            RunCollection = new(StringComparer.Ordinal);

        private static bool lifetimeInitialized;
        private static bool sessionInitialized;
        private static bool isDirty;

        private static string? activeSaveFile;

        // ====================================================
        // INITIALIZATION
        // ====================================================

        public static void InitializeSession()
        {
            ClearSession();

            InitializeLifetime();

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
                    string saved = ES3.Load<string>(
                        SaveKey,
                        activeSaveFile,
                        string.Empty
                    );

                    LoadCollection(saved, RunCollection);
                }
                catch (Exception ex)
                {
                    RunCollection.Clear();
                    activeSaveFile = null;

                    LethalLegendsPlugin.Log.LogWarning(
                        $"[SCRAP][COLLECTION] Load failed: {ex}"
                    );
                }
            }

            UpdateProgress();
            CheckAchievements();
        }

        private static void InitializeLifetime()
        {
            if (lifetimeInitialized)
                return;

            string saved = AchievementProgressManager.GetValue(
                ProgressKeys.LifetimeScrapCollection
            );

            LoadCollection(saved, LifetimeCollection);

            lifetimeInitialized = true;
        }

        private static void LoadCollection(
            string saved,
            HashSet<string> collection)
        {
            collection.Clear();

            foreach (string assetName in saved.Split(
                new[] { ',' },
                StringSplitOptions.RemoveEmptyEntries))
            {
                if (ScrapCatalog.IsVanilla(assetName))
                    collection.Add(assetName);
            }
        }

        // ====================================================
        // COLLECTION
        // ====================================================

        public static void RecordPickup(GrabbableObject item)
        {
            if (!sessionInitialized ||
                item == null ||
                !item.itemProperties.isScrap)
                return;

            string assetName = item.itemProperties.name;

            if (!ScrapCatalog.IsVanilla(assetName))
                return;

            bool lifetimeChanged =
                LifetimeCollection.Add(assetName);

            bool runChanged =
                RunCollection.Add(assetName);

            if (!lifetimeChanged && !runChanged)
                return;

            if (lifetimeChanged)
            {
                AchievementProgressManager.SetValue(
                    ProgressKeys.LifetimeScrapCollection,
                    string.Join(",", LifetimeCollection)
                );
            }

            if (runChanged)
                isDirty = true;

            UpdateProgress();
            CheckAchievements();
        }

        private static void UpdateProgress()
        {
            AchievementProgressManager.SetCounter(
                ProgressKeys.LifetimeScrapTypesCount,
                LifetimeCollection.Count
            );

            AchievementProgressManager.SetCounter(
                ProgressKeys.RunScrapTypesCount,
                RunCollection.Count
            );
        }

        private static void CheckAchievements()
        {
            if (ScrapCatalog.ContainsAll(LifetimeCollection))
            {
                AchievementManager.Unlock(
                    "scrap_professeur_chen"
                );
            }

            if (ScrapCatalog.ContainsAll(RunCollection))
            {
                AchievementManager.Unlock(
                    "scrap_gotta_catch_them_all"
                );
            }
        }

        // ====================================================
        // PERSISTENCE
        // ====================================================

        public static void CommitDay()
        {
            if (!sessionInitialized)
                return;

            SaveRun();
        }

        private static void SaveRun()
        {
            if (!sessionInitialized ||
                !isDirty ||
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
                    string.Join(",", RunCollection),
                    activeSaveFile
                );

                isDirty = false;
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[SCRAP][COLLECTION] Save failed: {ex}"
                );
            }
        }

        // ====================================================
        // RESET
        // ====================================================

        public static void ResetRun()
        {
            if (!sessionInitialized)
                return;

            RunCollection.Clear();

            isDirty = true;

            UpdateProgress();
            SaveRun();
        }

        public static void EndSession()
        {
            ClearSession();

            AchievementProgressManager.ResetCounter(
                ProgressKeys.RunScrapTypesCount
            );
        }

        private static void ClearSession()
        {
            RunCollection.Clear();

            sessionInitialized = false;
            isDirty = false;
            activeSaveFile = null;
        }
    }
}