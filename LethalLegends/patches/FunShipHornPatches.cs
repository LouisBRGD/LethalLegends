using HarmonyLib;
using LethalLegends.Achievements;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(ShipAlarmCord), "HoldCordDown")]
    internal static class FunShipHornPatch
    {
        private static void Prefix(
            bool ___hornBlaring,
            out bool __state)
        {
            __state = !___hornBlaring &&
                !AchievementManager.IsUnlocked(
                    "fun_tut_tut_fdp");
        }

        private static void Postfix(
            bool ___hornBlaring,
            bool ___localClientHoldingCord,
            bool __state)
        {
            if (!__state ||
                !___hornBlaring ||
                !___localClientHoldingCord)
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                !player.isInHangarShipRoom)
                return;

            AchievementManager.Unlock("fun_tut_tut_fdp");
        }
    }
}