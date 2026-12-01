using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(HauntedMaskItem), "ItemActivate")]
    internal static class FunMaskActivationPatch
    {
        private static void Postfix(
            HauntedMaskItem __instance,
            bool buttonDown,
            bool ___maskOn,
            bool ___attaching,
            bool ___finishedAttaching)
        {
            if (AchievementManager.IsUnlocked(
                "fun_selection_naturelle"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (!__instance.IsOwner ||
                !__instance.maskIsHaunted ||
                player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                __instance.playerHeldBy != player ||
                ___attaching ||
                ___finishedAttaching)
            {
                FunMaskTracker.Cancel(__instance);
                return;
            }

            if (buttonDown && ___maskOn)
                FunMaskTracker.BeginHold(__instance);
            else if (!buttonDown && !___maskOn)
                FunMaskTracker.EndHold(__instance);
        }
    }

    [HarmonyPatch(typeof(HauntedMaskItem),
        "AttachToPlayerOnLocalClient")]
    internal static class FunMaskAttachmentPatch
    {
        private static void Postfix(HauntedMaskItem __instance)
        {
            FunMaskTracker.Cancel(__instance);
        }
    }

    [HarmonyPatch(typeof(HauntedMaskItem),
        "CancelAttachToPlayerOnLocalClient")]
    internal static class FunMaskCancelPatch
    {
        private static void Postfix(HauntedMaskItem __instance)
        {
            FunMaskTracker.Cancel(__instance);
        }
    }
}