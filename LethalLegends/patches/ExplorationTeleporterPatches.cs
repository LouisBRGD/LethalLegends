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
                player != GameNetworkManager.Instance?.localPlayerController ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                !player.isInsideFactory ||
                player.isInElevator)
                return;

            ExplorationFacilityTracker.ResetVisit();

            ExplorationShipExitPatch.RecordPosition(false);

            LethalLegendsPlugin.Log.LogDebug(
                "[EXPLORATION][TELEPORTER] Inverse teleport completed");
        }
    }
}