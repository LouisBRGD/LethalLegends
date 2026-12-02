using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB), "TeleportPlayer")]
    internal static class ExplorationNormalTeleporterPatch
    {
        private static void Prefix(
            PlayerControllerB __instance,
            out bool __state)
        {
            __state =
                __instance ==
                    GameNetworkManager.Instance?.localPlayerController &&
                !__instance.isPlayerDead &&
                __instance.isPlayerControlled &&
                __instance.shipTeleporterId == 1 &&
                __instance.isInElevator &&
                __instance.isInHangarShipRoom &&
                !__instance.isInsideFactory;
        }

        private static void Postfix(bool __state)
        {
            if (!__state)
                return;

            ExplorationFacilityTracker.ResetVisit();

            ExplorationShipExitPatch.RecordPosition(true);
            FunTeleporterTracker.RecordNormalTeleport();

            LethalLegendsPlugin.Log.LogDebug(
                "[EXPLORATION][TELEPORTER] Returned to ship");
        }
    }

    [HarmonyPatch(
        typeof(ShipTeleporter),
        "TeleportPlayerOutWithInverseTeleporter")]
    internal static class ExplorationInverseTeleporterPatch
    {
        private static void Postfix(int playerObj)
        {
            var players = StartOfRound.Instance?.allPlayerScripts;

            if (players == null ||
                playerObj < 0 ||
                playerObj >= players.Length)
                return;

            var player = players[playerObj];

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                !player.isInsideFactory ||
                player.isInElevator)
                return;

            FunInverseSurvivalTracker.RecordTeleport(player);

            if (player !=
                GameNetworkManager.Instance?.localPlayerController)
                return;

            ExplorationFacilityTracker.ResetVisit();

            ExplorationShipExitPatch.RecordPosition(false);

            FunTeleporterTracker.RecordInverseTeleport();

            LegendaryDayTracker.RecordInverseTeleport();

            LethalLegendsPlugin.Log.LogDebug(
                "[EXPLORATION][TELEPORTER] Inverse teleport completed");
        }


    }
    [HarmonyPatch(
    typeof(PlayerControllerB),
    "DropAllHeldItemsAndSync")]
    internal static class FunTeleportInventoryPatch
    {
        private static void Prefix(PlayerControllerB __instance)
        {
            if (__instance !=
                GameNetworkManager.Instance?.localPlayerController)
                return;

            FunTeleporterTracker.ResetPendingTeleport();

            if (__instance.isPlayerDead ||
                !__instance.isPlayerControlled ||
                __instance.shipTeleporterId != 1)
                return;

            FunTeleporterTracker.CaptureInventoryBeforeTeleport(
                __instance
            );
        }
    }
}