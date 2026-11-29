using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(EntranceTeleport), "TeleportPlayer")]
    internal static class ExplorationFacilityTeleportPatch
    {
        private static void Prefix(out bool? __state)
        {
            __state = null;

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            __state = player.isInsideFactory;
        }

        private static void Postfix(
            EntranceTeleport __instance,
            bool? __state)
        {
            if (!__state.HasValue)
                return;

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            bool isInside = player.isInsideFactory;

            // Le joueur doit avoir réellement changé de zone.
            if (__state.Value == isInside)
                return;

            // Vérifie que la direction correspond à l'accès utilisé.
            if (isInside != __instance.isEntranceToBuilding)
                return;

            ExplorationFacilityTracker.RecordTeleport(
                __instance.entranceId,
                isInside);
        }
    }
}