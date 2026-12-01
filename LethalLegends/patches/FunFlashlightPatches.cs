using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(FlashlightItem), "ItemActivate")]
    internal static class FunFlashlightTogglePatch
    {
        private static void Postfix(
            FlashlightItem __instance,
            bool used,
            bool buttonDown,
            int ___flashlightInterferenceLevel)
        {
            if (!buttonDown ||
                !__instance.IsOwner ||
                ___flashlightInterferenceLevel >= 2 ||
                AchievementManager.IsUnlocked("fun_versailles"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                __instance.playerHeldBy != player)
                return;

            FunFlashlightTracker.RecordToggle(
                __instance,
                used);
        }
    }
}