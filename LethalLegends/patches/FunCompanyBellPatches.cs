using HarmonyLib;
using GameNetcodeStuff;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(
        typeof(AnimatedObjectTrigger),
        "TriggerAnimation")]
    internal static class FunCompanyBellPatch
    {
        private static bool IsCompanyBell(
            AnimatedObjectTrigger instance,
            PlayerControllerB playerWhoTriggered)
        {
            var localPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            if (localPlayer == null ||
                playerWhoTriggered != localPlayer ||
                localPlayer.isPlayerDead ||
                !localPlayer.isPlayerControlled)
                return false;

            var level = StartOfRound.Instance?.currentLevel;

            if (level == null || level.levelID != 3)
                return false;

            if (instance.animationString != "press" ||
                instance.isBool ||
                instance.triggerByChance)
                return false;

            return instance.transform.parent?.name == "BellDinger";
        }

        private static void Prefix(
            AnimatedObjectTrigger __instance,
            PlayerControllerB playerWhoTriggered,
            out bool __state)
        {
            __state = IsCompanyBell(
                __instance,
                playerWhoTriggered);

            if (__state)
                FunCompanyBellTracker.RecordRingForAttack();
        }

        private static void Postfix(bool __state)
        {
            if (__state)
                FunCompanyBellTracker.RecordRing();
        }
    }

    [HarmonyPatch(typeof(DepositItemsDesk), "Attack")]
    internal static class FunCompanyAttackPatch
    {
        private static void Postfix(DepositItemsDesk __instance)
        {
            if (!__instance.attacking)
                return;

            FunCompanyBellTracker.RecordAttack();
        }
    }

    [HarmonyPatch(
        typeof(DepositItemsDesk),
        "FinishKillAnimation")]
    internal static class FunCompanyAttackFinishedPatch
    {
        private static void Postfix()
        {
            FunCompanyBellTracker.RecordAttackFinished();
        }
    }
}