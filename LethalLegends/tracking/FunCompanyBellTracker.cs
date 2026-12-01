using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunCompanyBellTracker
    {
        private const float AttackWindow = 10f;

        private static int visitRings;

        private static float lastRingTime =
            float.NegativeInfinity;

        private static bool pendingAttackSurvival;

        public static void RecordRing()
        {
            RecordTotalRing();
            RecordVisitRing();
        }

        public static void RecordRingForAttack()
        {
            if (AchievementManager.IsUnlocked("fun_petit_filou"))
                return;

            lastRingTime = Time.realtimeSinceStartup;
        }

        private static void RecordTotalRing()
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalCompanyBellRings);

            if (total >= 1)
                AchievementManager.Unlock("fun_serveur");

            if (total >= 10)
                AchievementManager.Unlock("fun_ding_dong");

            if (total >= 100)
                AchievementManager.Unlock("fun_harceleur");
        }

        private static void RecordVisitRing()
        {
            if (visitRings >= 10)
                return;

            visitRings++;

            if (visitRings == 10)
                AchievementManager.Unlock("fun_driiiiiiing");
        }

        public static void RecordAttack()
        {
            if (AchievementManager.IsUnlocked("fun_petit_filou"))
                return;

            if (Time.realtimeSinceStartup - lastRingTime >
                AttackWindow)
                return;

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            pendingAttackSurvival = true;
            lastRingTime = float.NegativeInfinity;
        }

        public static void RecordAttackFinished()
        {
            if (!pendingAttackSurvival)
                return;

            pendingAttackSurvival = false;

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            AchievementManager.Unlock("fun_petit_filou");
        }

        public static void RecordDeath()
        {
            pendingAttackSurvival = false;
            lastRingTime = float.NegativeInfinity;
        }

        public static void ResetVisit()
        {
            visitRings = 0;
            pendingAttackSurvival = false;
            lastRingTime = float.NegativeInfinity;
        }
    }
}