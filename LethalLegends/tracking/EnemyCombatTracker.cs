using System.Collections.Generic;
using GameNetcodeStuff;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class EnemyCombatTracker
    {
        private static readonly HashSet<EnemyAI>
            EnemiesThatDamagedTeammate = new();

        private static readonly HashSet<EnemyAI>
            EnemiesThatKilledTeammate = new();

        public static void ResetRound()
        {
            EnemiesThatDamagedTeammate.Clear();
            EnemiesThatKilledTeammate.Clear();
        }

        private static bool IsTeammate(
            PlayerControllerB? player)
        {
            var localPlayer = GameNetworkManager.Instance
                ?.localPlayerController;

            return localPlayer != null &&
                   player != null &&
                   player != localPlayer;
        }

        public static void RecordTeammateDamage(
            EnemyAI enemy,
            PlayerControllerB player)
        {
            if (enemy == null || !IsTeammate(player))
                return;

            EnemiesThatDamagedTeammate.Add(enemy);
        }

        public static void RecordTeammateDeath(
            EnemyAI enemy,
            PlayerControllerB player)
        {
            if (enemy == null || !IsTeammate(player))
                return;

            EnemiesThatKilledTeammate.Add(enemy);
        }

        public static void ConfirmKill(EnemyAI enemy)
        {
            if (EnemiesThatDamagedTeammate.Remove(enemy))
            {
                AchievementManager.Unlock("kill_bodyguard");
            }

            if (EnemiesThatKilledTeammate.Remove(enemy))
            {
                AchievementManager.Unlock("kill_vengeance");

                if (enemy is FlowermanAI)
                {
                    AchievementManager.Unlock("kill_john_wick");
                }
            }
        }
    }
}