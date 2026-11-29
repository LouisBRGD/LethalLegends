using GameNetcodeStuff;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class ScrapInventoryTracker
    {
        private const float PoundsMultiplier = 105f;

        public static void CheckInventory(PlayerControllerB player)
        {
            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                player.ItemSlots == null)
                return;

            int scrapCount = 0;
            float scrapWeight = 0f;
            bool allAbove50 = player.ItemSlots.Length >= 4;

            foreach (var item in player.ItemSlots)
            {
                if (item == null || !item.itemProperties.isScrap)
                {
                    allAbove50 = false;
                    continue;
                }

                scrapCount++;

                scrapWeight += System.Math.Max(
                    0f,
                    item.itemProperties.weight - 1f
                );

                if (item.scrapValue <= 50)
                    allAbove50 = false;
            }

            var extraItem = player.ItemOnlySlot;

            if (extraItem != null &&
                extraItem.itemProperties.isScrap)
            {
                scrapCount++;

                scrapWeight += System.Math.Max(
                    0f,
                    extraItem.itemProperties.weight - 1f
                );
            }

            if (scrapCount >= 4)
                AchievementManager.Unlock("scrap_mains_pleines");

            if (scrapWeight * PoundsMultiplier > 100f)
                AchievementManager.Unlock("scrap_atlas");

            if (allAbove50)
                AchievementManager.Unlock("scrap_rolex");
        }

        public static void CaptureDayResult()
        {
            var player = GameNetworkManager.Instance?
                .localPlayerController;

            var level = StartOfRound.Instance?.currentLevel;

            if (level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap)
                return;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                !player.isInHangarShipRoom ||
                player.ItemSlots == null ||
                player.ItemSlots.Length < 4)
                return;

            foreach (var item in player.ItemSlots)
            {
                if (item == null ||
                    !item.itemProperties.isScrap ||
                    item.scrapValue <= 100)
                    return;
            }

            AchievementManager.Unlock("scrap_louis_vuitton");
        }
    }
}