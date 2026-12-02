using System;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class LegendaryStreakTracker
    {
        private const string SaveKey =
            "LethalLegends_LegendaryDayStreaks";

        private const string ChosenOneId =
            "legendary_the_chosen_one";

        private const string ImmortalId =
            "legendary_the_immortal";

        private const long ChosenOneTarget = 5;
        private const long ImmortalTarget = 20;

        private static string? activeSaveFile;
        private static bool sessionInitialized;

        private static long chosenOneStreak;
        private static long immortalStreak;

        public static void InitializeSession()
        {
            Clear();

            if (!HasPendingAchievements())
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
                        new long[] { 0, 0 }
                    );

                    if (data.Length != 2 ||
                        data[0] < 0 ||
                        data[1] < 0)
                    {
                        throw new FormatException(
                            "Invalid legendary streak data."
                        );
                    }

                    chosenOneStreak = Math.Min(
                        data[0],
                        ChosenOneTarget
                    );

                    immortalStreak = Math.Min(
                        data[1],
                        ImmortalTarget
                    );
                }
                catch (Exception ex)
                {
                    chosenOneStreak = 0;
                    immortalStreak = 0;
                    activeSaveFile = null;

                    LethalLegendsPlugin.Log.LogWarning(
                        $"[LEGENDARY][STREAK] Load failed: {ex}"
                    );
                }
            }

            UpdateProgress();
            CheckAchievements();
        }

        public static void InvalidateStreaks(bool invalidateChosenOne, bool invalidateImmortal)
        {
            if (!sessionInitialized)
                return;

            bool changed = false;

            if (invalidateChosenOne &&
                chosenOneStreak > 0 &&
                !AchievementManager.IsUnlocked(ChosenOneId))
            {
                chosenOneStreak = 0;
                changed = true;
            }

            if (invalidateImmortal &&
                immortalStreak > 0 &&
                !AchievementManager.IsUnlocked(ImmortalId))
            {
                immortalStreak = 0;
                changed = true;
            }

            if (!changed)
                return;

            UpdateProgress();
            SaveRun();
        }

        public static void RecordDay(
            bool chosenOneQualified,
            bool immortalQualified)
        {
            if (!sessionInitialized)
                return;

            long previousChosenOne = chosenOneStreak;
            long previousImmortal = immortalStreak;

            if (!AchievementManager.IsUnlocked(ChosenOneId))
            {
                chosenOneStreak = chosenOneQualified
                    ? Math.Min(
                        chosenOneStreak + 1,
                        ChosenOneTarget)
                    : 0;
            }

            if (!AchievementManager.IsUnlocked(ImmortalId))
            {
                immortalStreak = immortalQualified
                    ? Math.Min(
                        immortalStreak + 1,
                        ImmortalTarget)
                    : 0;
            }

            if (previousChosenOne == chosenOneStreak &&
                previousImmortal == immortalStreak)
                return;

            UpdateProgress();
            CheckAchievements();
            SaveRun();
        }

        private static void CheckAchievements()
        {
            if (chosenOneStreak >= ChosenOneTarget)
                AchievementManager.Unlock(ChosenOneId);

            if (immortalStreak >= ImmortalTarget)
                AchievementManager.Unlock(ImmortalId);
        }

        private static void UpdateProgress()
        {
            if (!AchievementManager.IsUnlocked(ChosenOneId))
            {
                AchievementProgressManager.SetCounter(
                    ProgressKeys.LegendaryChosenOneStreak,
                    chosenOneStreak);
            }

            if (!AchievementManager.IsUnlocked(ImmortalId))
            {
                AchievementProgressManager.SetCounter(
                    ProgressKeys.LegendaryImmortalStreak,
                    immortalStreak);
            }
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
                        chosenOneStreak,
                        immortalStreak
                    },
                    activeSaveFile
                );
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[LEGENDARY][STREAK] Save failed: {ex}"
                );
            }
        }

        public static void ResetRun()
        {
            if (!sessionInitialized ||
                !HasPendingAchievements())
                return;

            chosenOneStreak = 0;
            immortalStreak = 0;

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
            sessionInitialized = false;
            activeSaveFile = null;

            chosenOneStreak = 0;
            immortalStreak = 0;
        }

        private static bool HasPendingAchievements()
        {
            return
                !AchievementManager.IsUnlocked(ChosenOneId) ||
                !AchievementManager.IsUnlocked(ImmortalId);
        }
    }
}