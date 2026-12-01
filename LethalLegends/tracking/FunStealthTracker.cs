using System.Collections;
using System.Collections.Generic;
using GameNetcodeStuff;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunStealthTracker
    {
        private const float RequiredDuration = 30f;
        private const float DistanceSquared = 25f;

        private static readonly WaitForSeconds CheckInterval =
            new(1f);

        private static readonly Dictionary<EnemyAI, float>
            NearbyEnemies = new();

        private static readonly List<EnemyAI>
            EnemiesToRemove = new();

        private static StartOfRound? coroutineOwner;
        private static Coroutine? trackingCoroutine;

        private static bool qualified;

        public static void BeginDay(StartOfRound round)
        {
            ResetDay();

            if (AchievementManager.IsUnlocked(
                "fun_assassins_creed"))
                return;

            var level = round.currentLevel;

            if (level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap)
                return;

            coroutineOwner = round;

            trackingCoroutine = round.StartCoroutine(
                TrackNearbyEnemies());
        }

        private static IEnumerator TrackNearbyEnemies()
        {
            while (!qualified)
            {
                yield return CheckInterval;

                var player = GameNetworkManager.Instance?
                    .localPlayerController;

                var round = StartOfRound.Instance;

                if (player == null ||
                    player.isPlayerDead ||
                    !player.isPlayerControlled ||
                    round == null ||
                    round.shipIsLeaving ||
                    round.inShipPhase)
                {
                    NearbyEnemies.Clear();
                    continue;
                }

                if (player.isInHangarShipRoom ||
                    RoundManager.Instance == null)
                {
                    NearbyEnemies.Clear();
                    continue;
                }

                CheckNearbyEnemies(player);
            }

            NearbyEnemies.Clear();
            EnemiesToRemove.Clear();

            trackingCoroutine = null;
            coroutineOwner = null;
        }

        private static void CheckNearbyEnemies(
            PlayerControllerB player)
        {
            Vector3 position = player.transform.position;
            float now = Time.time;

            EnemiesToRemove.Clear();

            foreach (var entry in NearbyEnemies)
            {
                if (!IsNearby(entry.Key, position))
                    EnemiesToRemove.Add(entry.Key);
            }

            foreach (var enemy in EnemiesToRemove)
                NearbyEnemies.Remove(enemy);

            foreach (var enemy in
                RoundManager.Instance.SpawnedEnemies)
            {
                if (!IsNearby(enemy, position))
                    continue;

                if (!NearbyEnemies.TryGetValue(
                    enemy, out float startTime))
                {
                    NearbyEnemies[enemy] = now;
                    continue;
                }

                if (now - startTime >= RequiredDuration)
                {
                    qualified = true;
                    return;
                }
            }
        }

        private static bool IsNearby(
            EnemyAI enemy,
            Vector3 position)
        {
            return enemy != null &&
                !enemy.isEnemyDead &&
                (enemy.transform.position - position)
                    .sqrMagnitude <= DistanceSquared;
        }

        public static void RecordAttack(
            EnemyAI enemy,
            PlayerControllerB? attacker)
        {
            if (trackingCoroutine == null ||
                qualified ||
                NearbyEnemies.Count == 0)
                return;

            var localPlayer = GameNetworkManager.Instance?
                .localPlayerController;

            if (localPlayer == null ||
                attacker != localPlayer)
                return;

            NearbyEnemies.Remove(enemy);
        }

        public static void CaptureDayResult()
        {
            if (qualified)
            {
                var player = GameNetworkManager.Instance?
                    .localPlayerController;

                if (player != null &&
                    !player.isPlayerDead &&
                    player.isPlayerControlled &&
                    player.isInHangarShipRoom)
                {
                    AchievementManager.Unlock(
                        "fun_assassins_creed");
                }
            }

            ResetDay();
        }

        public static void ResetDay()
        {
            if (coroutineOwner != null &&
                trackingCoroutine != null)
            {
                coroutineOwner.StopCoroutine(
                    trackingCoroutine);
            }

            trackingCoroutine = null;
            coroutineOwner = null;

            qualified = false;

            NearbyEnemies.Clear();
            EnemiesToRemove.Clear();
        }
    }
}