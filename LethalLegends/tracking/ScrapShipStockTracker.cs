using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class ScrapShipStockTracker
    {
        public static void CaptureDayResult()
        {
            if (AchievementManager.IsUnlocked(
                "scrap_banque_de_france"))
                return;

            var round = StartOfRound.Instance;

            if (round == null ||
                round.currentLevel == null ||
                !round.currentLevel.planetHasTime ||
                !round.currentLevel.spawnEnemiesAndScrap)
                return;

            var items = UnityEngine.Object.FindObjectsByType<GrabbableObject>(FindObjectsSortMode.None);

            long total = 0;

            foreach (var item in items)
            {
                if (item == null ||
                    !item.itemProperties.isScrap ||
                    !item.isInShipRoom)
                    continue;

                total += System.Math.Max(0, item.scrapValue);

                if (total > 500)
                {
                    AchievementManager.Unlock(
                        "scrap_banque_de_france"
                    );

                    return;
                }
            }
        }
    }
}