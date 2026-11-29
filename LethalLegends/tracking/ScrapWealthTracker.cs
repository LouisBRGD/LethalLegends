using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class ScrapWealthTracker
    {
        private static Terminal? cachedTerminal;

        public static void CheckCurrentCredits()
        {
            if (cachedTerminal == null)
            {
                cachedTerminal = UnityEngine.Object.FindFirstObjectByType<Terminal>();
            }

            if (cachedTerminal == null)
                return;

            CheckCredits(cachedTerminal.groupCredits);
        }

        public static void CheckCredits(int credits)
        {
            var player = GameNetworkManager.Instance?.localPlayerController;

            if (player == null || !player.isPlayerControlled)
                return;
            if (credits == 0)
                AchievementManager.Unlock("scrap_rsa");

            if (credits > 1000)
                AchievementManager.Unlock("scrap_nouveau_riche");

            if (credits > 5000)
                AchievementManager.Unlock("scrap_capitaliste");

            if (credits > 10000)
                AchievementManager.Unlock("scrap_jeff_bezos");
        }

        public static void Reset()
        {
            cachedTerminal = null;
        }
    }
}