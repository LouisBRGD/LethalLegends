using System;
using System.Collections.Generic;
using GameNetcodeStuff;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class FunInverseSurvivalTracker
    {
        private const string SaveKey =
            "LethalLegends_InverseTeleportSurvivalStreak";

        private static readonly HashSet<ulong>
            DayPlayers = new();

        private static readonly HashSet<ulong>
            TeleportedPlayers = new();

        private static bool sessionInitialized;
        private static bool dayActive;
        private static bool resultCaptured;
        private static bool survivedWithTeleport;
        private static bool teamSucceeded;
        private static bool diedDuringDay;

        private static string? activeSaveFile;
        private static long streak;
        private static bool isDirty;

        public static void InitializeSession()
        {
            ClearSession();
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
                    streak = Math.Max(
                        0L,
                        ES3.Load<long>(
                            SaveKey,
                            activeSaveFile,
                            0L)
                    );
                }
                catch (Exception ex)
                {
                    streak = 0;
                    activeSaveFile = null;

                    LethalLegendsPlugin.Log.LogWarning(
                        $"[FUN][INVERSE] Load failed: {ex.Message}");
                }
            }

            UpdateProgress();
            CheckStreak();
        }

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (!sessionInitialized ||
                AreAllAchievementsUnlocked() ||
                level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap)
                return;

            var players =
                StartOfRound.Instance?.allPlayerScripts;

            if (players == null)
                return;

            foreach (var player in players)
            {
                if (player != null &&
                    player.isPlayerControlled &&
                    !player.isPlayerDead)
                {
                    DayPlayers.Add(player.playerClientId);
                }
            }

            dayActive = DayPlayers.Count > 0;
        }

        public static void RecordTeleport(
            PlayerControllerB player)
        {
            if (!dayActive ||
                player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            if (DayPlayers.Contains(player.playerClientId))
            {
                TeleportedPlayers.Add(
                    player.playerClientId);
            }
        }

        public static void RecordDeath()
        {
            if (!dayActive)
                return;

            diedDuringDay = true;

            if (streak == 0)
                return;

            streak = 0;
            isDirty = true;

            UpdateProgress();
            SaveRun();
        }

        public static void CaptureDayResult()
        {
            if (!dayActive || resultCaptured)
                return;

            dayActive = false;
            resultCaptured = true;

            var localPlayer =
                GameNetworkManager.Instance?
                    .localPlayerController;

            survivedWithTeleport =
                !diedDuringDay &&
                HasSurvived(localPlayer) &&
                TeleportedPlayers.Contains(
                    localPlayer!.playerClientId);

            teamSucceeded = survivedWithTeleport && !AchievementManager.IsUnlocked("fun_roulette_russe") && CheckTeamSurvival();
        }

        private static bool HasSurvived(
            PlayerControllerB? player)
        {
            return player != null &&
                   player.isPlayerControlled &&
                   !player.isPlayerDead &&
                   player.isInHangarShipRoom;
        }

        private static bool CheckTeamSurvival()
        {
            if (DayPlayers.Count < 2 ||
                !DayPlayers.IsSubsetOf(TeleportedPlayers))
                return false;

            var players =
                StartOfRound.Instance?.allPlayerScripts;

            if (players == null)
                return false;

            int survivors = 0;

            foreach (var player in players)
            {
                if (player == null)
                    continue;

                if (!DayPlayers.Contains(player.playerClientId))
                {
                    if (player.isPlayerControlled)
                        return false;

                    continue;
                }

                if (!HasSurvived(player))
                    return false;

                survivors++;
            }

            return survivors == DayPlayers.Count;
        }

        public static void CommitDay()
        {
            if (!sessionInitialized || !resultCaptured)
                return;

            if (survivedWithTeleport)
            {
                AchievementManager.Unlock("fun_chad");

                if (streak < long.MaxValue)
                {
                    streak++;
                    isDirty = true;
                }
            }
            else if (streak != 0)
            {
                streak = 0;
                isDirty = true;
            }

            if (teamSucceeded)
            {
                AchievementManager.Unlock(
                    "fun_roulette_russe");
            }

            UpdateProgress();
            CheckStreak();
            SaveRun();
            ResetDay();
        }

        private static void UpdateProgress()
        {
            AchievementProgressManager.SetCounter(
                ProgressKeys.InverseTeleportSurvivalStreak,
                streak);
        }

        private static void CheckStreak()
        {
            if (streak >= 10)
            {
                AchievementManager.Unlock(
                    "fun_roi_demon_immortel");
            }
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
                    streak,
                    activeSaveFile);

                isDirty = false;
            }
            catch (Exception ex)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"[FUN][INVERSE] Save failed: {ex.Message}");
            }
        }

        public static void ResetRun()
        {
            if (!sessionInitialized)
                return;

            ResetDay();

            streak = 0;
            isDirty = true;

            UpdateProgress();
            SaveRun();
        }

        public static void EndSession()
        {
            ClearSession();
            UpdateProgress();
        }

        private static void ClearSession()
        {
            ResetDay();

            streak = 0;
            isDirty = false;
            activeSaveFile = null;
            sessionInitialized = false;
        }

        private static void ResetDay()
        {
            DayPlayers.Clear();
            TeleportedPlayers.Clear();

            dayActive = false;
            resultCaptured = false;
            survivedWithTeleport = false;
            teamSucceeded = false;
            diedDuringDay = false;
        }

        private static bool AreAllAchievementsUnlocked()
        {
            return AchievementManager.IsUnlocked("fun_chad") &&
                   AchievementManager.IsUnlocked("fun_roulette_russe") &&
                   AchievementManager.IsUnlocked("fun_roi_demon_immortel");
        }
    }
}