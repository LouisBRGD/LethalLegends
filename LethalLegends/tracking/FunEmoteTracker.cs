using GameNetcodeStuff;
using LethalLegends.Achievements;
using UnityEngine;
using System.Collections.Generic;

namespace LethalLegends.Tracking
{
    internal static class FunEmoteTracker
    {
        private const float PointDistanceSquared = 25f;
        private const float PointDirectionThreshold = 0.9f;
        private const float DanceDistanceSquared = 25f;
        private const int RequiredEnemyTypes = 3;
        private static readonly HashSet<EnemyType> DancedEnemyTypes = new();
        private static bool dayActive;

        public static void RecordEmote(PlayerControllerB player, int emoteID)
        {
            if (emoteID == 2)
                CheckPointing(player);
            else if (emoteID == 1)
                CheckDancing(player);
        }

        private static void CheckPointing(
            PlayerControllerB player)
        {
            if (AchievementManager.IsUnlocked("fun_malpoli"))
                return;

            if (StartOfRound.Instance == null ||
                player.gameplayCamera == null)
                return;

            var camera = player.gameplayCamera.transform;

            foreach (var teammate in
                StartOfRound.Instance.allPlayerScripts)
            {
                if (teammate == null ||
                    teammate == player ||
                    teammate.isPlayerDead ||
                    !teammate.isPlayerControlled)
                    continue;

                if ((teammate.transform.position -
                    player.transform.position).sqrMagnitude >
                    PointDistanceSquared)
                    continue;

                Vector3 direction =
                    teammate.transform.position +
                    Vector3.up -
                    camera.position;

                if (Vector3.Dot(
                    camera.forward,
                    direction.normalized) <
                    PointDirectionThreshold)
                    continue;

                AchievementManager.Unlock("fun_malpoli");
                return;
            }
        }

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            dayActive =
                level != null &&
                level.planetHasTime &&
                level.spawnEnemiesAndScrap;
        }

        private static void CheckDancing(PlayerControllerB player)
        {
            if (!dayActive)
                return;

            bool emoteDiffUnlocked =
                AchievementManager.IsUnlocked("fun_emote_diff");

            bool taunterUnlocked =
                AchievementManager.IsUnlocked(
                    "fun_taunter_professionnel");

            if (emoteDiffUnlocked && taunterUnlocked)
                return;

            int requiredTypes = taunterUnlocked
                ? 1
                : RequiredEnemyTypes;

            if (DancedEnemyTypes.Count >= requiredTypes ||
                RoundManager.Instance == null)
                return;

            Vector3 playerPosition = player.transform.position;

            foreach (var enemy in RoundManager.Instance.SpawnedEnemies)
            {
                if (enemy == null ||
                    enemy.isEnemyDead ||
                    enemy.enemyType == null)
                    continue;

                if (DancedEnemyTypes.Contains(enemy.enemyType))
                    continue;

                if ((enemy.transform.position - playerPosition)
                    .sqrMagnitude > DanceDistanceSquared)
                    continue;

                DancedEnemyTypes.Add(enemy.enemyType);

                if (DancedEnemyTypes.Count >= requiredTypes)
                    break;
            }
        }

        public static void CaptureDayResult()
        {
            if (!dayActive)
                return;

            var localPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            if (localPlayer != null &&
                !localPlayer.isPlayerDead &&
                localPlayer.isPlayerControlled &&
                localPlayer.isInHangarShipRoom)
            {
                if (DancedEnemyTypes.Count >= 1)
                    AchievementManager.Unlock("fun_emote_diff");

                if (DancedEnemyTypes.Count >= RequiredEnemyTypes)
                    AchievementManager.Unlock(
                        "fun_taunter_professionnel");
            }

            ResetDay();
        }

        public static void ResetDay()
        {
            dayActive = false;
            DancedEnemyTypes.Clear();
        }
    }
}