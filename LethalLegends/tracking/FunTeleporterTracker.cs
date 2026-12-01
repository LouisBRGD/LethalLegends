using LethalLegends.Achievements;
using GameNetcodeStuff;

namespace LethalLegends.Tracking
{
    internal static class FunTeleporterTracker
    {
        public static void RecordNormalTeleport()
        {
            if (hadScrapBeforeTeleport)
                AchievementManager.Unlock("fun_mauvais_timing");

            ResetPendingTeleport();

            if (AchievementManager.IsUnlocked("fun_ou_suis_je") &&
                AchievementManager.IsUnlocked("fun_son_goku") &&
                AchievementManager.IsUnlocked("fun_ultra_instinct"))
                return;

            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalNormalTeleports
            );

            if (total >= 1)
                AchievementManager.Unlock("fun_ou_suis_je");

            if (total >= 10)
                AchievementManager.Unlock("fun_son_goku");

            if (total >= 100)
                AchievementManager.Unlock("fun_ultra_instinct");
        }

        public static void RecordInverseTeleport()
        {
            if (AchievementManager.IsUnlocked("fun_terres_inconnues") &&
                AchievementManager.IsUnlocked("fun_speedrunner") &&
                AchievementManager.IsUnlocked("fun_fou_du_bus"))
                return;

            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalInverseTeleports
            );

            if (total >= 1)
                AchievementManager.Unlock("fun_terres_inconnues");

            if (total >= 10)
                AchievementManager.Unlock("fun_speedrunner");

            if (total >= 50)
                AchievementManager.Unlock("fun_fou_du_bus");
        }
        private static bool hadScrapBeforeTeleport;

        public static void CaptureInventoryBeforeTeleport(
            PlayerControllerB player)
        {
            hadScrapBeforeTeleport = false;
            if (AchievementManager.IsUnlocked("fun_mauvais_timing"))
                return;

            if (player.ItemSlots != null)
            {
                foreach (var item in player.ItemSlots)
                {
                    if (item != null && item.itemProperties.isScrap)
                    {
                        hadScrapBeforeTeleport = true;
                        return;
                    }
                }
            }

            var extraItem = player.ItemOnlySlot;

            hadScrapBeforeTeleport =
                extraItem != null &&
                extraItem.itemProperties.isScrap;
        }

        public static void ResetPendingTeleport()
        {
            hadScrapBeforeTeleport = false;
        }
    }
}