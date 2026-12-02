using System.Collections;
using System.Collections.Generic;
using GameNetcodeStuff;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunTeamEmoteTracker
    {
        private const string NightclubId = "fun_boite_de_nuit";
        private const string DeathDanceId = "fun_danse_de_la_mort";

        private static readonly WaitForSeconds CheckInterval =
            new(0.25f);

        private static readonly HashSet<ulong> DayPlayers = new();

        private static StartOfRound? coroutineOwner;
        private static Coroutine? trackingCoroutine;

        private static bool dayActive;
        private static bool deathDanceQualified;

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (AchievementManager.IsUnlocked(DeathDanceId) ||
                level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap)
                return;

            var round = StartOfRound.Instance;

            if (round == null || round.allPlayerScripts == null)
                return;

            foreach (var player in round.allPlayerScripts)
            {
                if (player == null ||
                    !player.isPlayerControlled ||
                    player.isPlayerDead)
                    continue;

                DayPlayers.Add(player.playerClientId);
            }

            dayActive = DayPlayers.Count >= 2;
        }

        public static void RecordEmote(
            PlayerControllerB player,
            int emoteId)
        {
            StopTracking();

            if (emoteId != 1 ||
                !IsDancing(player) ||
                !HasPendingAchievement())
                return;

            var round = StartOfRound.Instance;

            if (round == null)
                return;

            coroutineOwner = round;

            trackingCoroutine = round.StartCoroutine(
                TrackTeamDance(player, round));
        }

        private static bool HasPendingAchievement()
        {
            if (!AchievementManager.IsUnlocked(NightclubId))
                return true;

            var round = StartOfRound.Instance;

            return dayActive &&
                   !deathDanceQualified &&
                   !AchievementManager.IsUnlocked(DeathDanceId) &&
                   round != null &&
                   !round.inShipPhase &&
                   !round.shipIsLeaving &&
                   round.currentLevel != null &&
                   round.currentLevel.currentWeather ==
                       LevelWeatherType.Eclipsed;
        }

        private static IEnumerator TrackTeamDance(
            PlayerControllerB localPlayer,
            StartOfRound round)
        {
            // Laisse le temps aux animations distantes
            // de se synchroniser.
            yield return CheckInterval;

            while (round != null &&
                   IsDancing(localPlayer) &&
                   HasPendingAchievement())
            {
                CheckTeamDance(round);

                if (!HasPendingAchievement())
                    break;

                yield return CheckInterval;
            }

            trackingCoroutine = null;
            coroutineOwner = null;
        }

        private static bool IsDancing(PlayerControllerB player)
        {
            return player != null &&
                   player.isPlayerControlled &&
                   !player.isPlayerDead &&
                   player.performingEmote &&
                   player.playerBodyAnimator != null &&
                   player.playerBodyAnimator.GetInteger(
                       "emoteNumber") == 1;
        }

        private static void CheckTeamDance(StartOfRound round)
        {
            if (round.allPlayerScripts == null)
                return;

            bool allInShip =
                !AchievementManager.IsUnlocked(NightclubId);

            bool allOutside =
                dayActive &&
                !deathDanceQualified &&
                !AchievementManager.IsUnlocked(DeathDanceId) &&
                !round.inShipPhase &&
                !round.shipIsLeaving &&
                round.currentLevel != null &&
                round.currentLevel.currentWeather ==
                    LevelWeatherType.Eclipsed;

            int playerCount = 0;

            foreach (var player in round.allPlayerScripts)
            {
                if (player == null)
                    continue;

                bool wasPresent =
                    DayPlayers.Contains(player.playerClientId);

                if (!player.isPlayerControlled)
                {
                    if (player.isPlayerDead)
                        allInShip = false;

                    if (wasPresent)
                        allOutside = false;

                    continue;
                }

                if (!IsDancing(player))
                    return;

                playerCount++;

                if (!player.isInHangarShipRoom)
                    allInShip = false;

                if (!wasPresent ||
                    player.isInsideFactory ||
                    player.isInElevator ||
                    player.isInHangarShipRoom)
                    allOutside = false;

                if (!allInShip && !allOutside)
                    return;
            }

            if (playerCount < 2)
                return;

            if (allInShip)
                AchievementManager.Unlock(NightclubId);

            if (allOutside &&
                playerCount == DayPlayers.Count)
                deathDanceQualified = true;
        }

        public static void CaptureDayResult()
        {
            if (dayActive &&
                deathDanceQualified &&
                !AchievementManager.IsUnlocked(DeathDanceId) &&
                HasTeamSurvived())
            {
                AchievementManager.Unlock(DeathDanceId);
            }

            ResetDay();
        }

        private static bool HasTeamSurvived()
        {
            var round = StartOfRound.Instance;

            if (round == null ||
                round.allPlayerScripts == null ||
                DayPlayers.Count < 2)
                return false;

            int survivors = 0;

            foreach (var player in round.allPlayerScripts)
            {
                if (player == null)
                    continue;

                if (!DayPlayers.Contains(player.playerClientId))
                {
                    if (player.isPlayerControlled)
                        return false;

                    continue;
                }

                if (!player.isPlayerControlled ||
                    player.isPlayerDead ||
                    !player.isInHangarShipRoom)
                    return false;

                survivors++;
            }

            return survivors == DayPlayers.Count;
        }

        public static void RecordDeath(PlayerControllerB player)
        {
            if (dayActive &&
                player != null &&
                DayPlayers.Contains(player.playerClientId))
            {
                dayActive = false;
                deathDanceQualified = false;
            }

            if (player ==
                GameNetworkManager.Instance?.localPlayerController)
            {
                StopTracking();
            }
        }

        private static void StopTracking()
        {
            if (coroutineOwner != null &&
                trackingCoroutine != null)
            {
                coroutineOwner.StopCoroutine(trackingCoroutine);
            }

            trackingCoroutine = null;
            coroutineOwner = null;
        }

        public static void ResetDay()
        {
            StopTracking();

            dayActive = false;
            deathDanceQualified = false;

            DayPlayers.Clear();
        }
    }
}