using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(ExtensionLadderItem), "StartLadderAnimation")]
    internal static class FunLadderDeploymentPatch
    {
        private static void Postfix(
            ExtensionLadderItem __instance,
            PlayerControllerB ___previousPlayerHeldBy,
            bool ___ladderAnimationBegun)
        {
            if (!___ladderAnimationBegun ||
                !__instance.IsOwner)
                return;

            if (AchievementManager.IsUnlocked("fun_architecte") &&
                AchievementManager.IsUnlocked("fun_ingenieur_autrement"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                ___previousPlayerHeldBy != player)
                return;

            FunLadderTracker.RecordDeployment(__instance);
        }
    }
}