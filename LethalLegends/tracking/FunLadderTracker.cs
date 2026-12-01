using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class FunLadderTracker
    {
        private const int RequiredLadders = 3;

        private static readonly HashSet<ulong> DeployedLadders = new();

        private static bool dayActive;

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            dayActive =
                level != null &&
                level.planetHasTime &&
                level.spawnEnemiesAndScrap;
        }

        public static void RecordDeployment(ExtensionLadderItem ladder)
        {
            if (!AchievementManager.IsUnlocked("fun_architecte"))
                AchievementManager.Unlock("fun_architecte");

            if (!dayActive ||
                AchievementManager.IsUnlocked("fun_ingenieur_autrement"))
                return;

            if (!DeployedLadders.Add(ladder.NetworkObjectId))
                return;

            if (DeployedLadders.Count >= RequiredLadders)
            {
                AchievementManager.Unlock("fun_ingenieur_autrement");
                DeployedLadders.Clear();
            }
        }

        public static void ResetDay()
        {
            dayActive = false;
            DeployedLadders.Clear();
        }
    }
}