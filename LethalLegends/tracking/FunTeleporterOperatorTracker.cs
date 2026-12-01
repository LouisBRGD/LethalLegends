using GameNetcodeStuff;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunTeleportOperatorTracker
    {
        private static ShipTeleporter? pendingTeleporter;
        private static float expiresAt;

        public static void RecordButtonPress(
            ShipTeleporter teleporter)
        {
            pendingTeleporter = teleporter;
            expiresAt = Time.realtimeSinceStartup + 10f;
        }

        public static bool ConsumeRequest(
            ShipTeleporter teleporter)
        {
            if (pendingTeleporter != teleporter)
                return false;

            bool valid =
                Time.realtimeSinceStartup <= expiresAt;

            Reset();

            return valid;
        }

        public static bool IsTeammate(
            PlayerControllerB player)
        {
            var localPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            return localPlayer != null &&
                   player != null &&
                   player != localPlayer;
        }

        public static bool IsInDanger(
            PlayerControllerB player)
        {
            if (AchievementManager.IsUnlocked(
                "fun_ange_de_la_mort"))
                return false;

            if (player.health <= 0 ||
                player.health >= 20)
                return false;

            var round = RoundManager.Instance;

            if (round == null)
                return false;

            foreach (var enemy in round.SpawnedEnemies)
            {
                if (enemy == null || enemy.isEnemyDead)
                    continue;

                if ((enemy.transform.position -
                     player.transform.position).sqrMagnitude <= 25f)
                {
                    return true;
                }
            }

            return false;
        }

        public static void RecordLivingTeleport(
            bool wasInDanger)
        {
            AchievementManager.Unlock(
                "fun_scientifique_fou");

            if (wasInDanger)
            {
                AchievementManager.Unlock(
                    "fun_ange_de_la_mort");
            }
        }

        public static void RecordBodyTeleport()
        {
            AchievementManager.Unlock("fun_too_late");
        }

        public static void Reset()
        {
            pendingTeleporter = null;
            expiresAt = 0f;
        }
    }
}