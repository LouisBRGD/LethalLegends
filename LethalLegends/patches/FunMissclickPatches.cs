using System.Collections;
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(GrabbableObject), "GrabItemOnClient")]
    internal static class FunMissclickPickupPatch
    {
        private static void Postfix(GrabbableObject __instance)
        {
            if (!__instance.IsOwner ||
                AchievementManager.IsUnlocked("fun_missclick"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                __instance.playerHeldBy != player)
                return;

            FunMissclickTracker.RecordPickup(__instance);
        }
    }

    [HarmonyPatch(typeof(PlayerControllerB),
        "waitToEndOfFrameToDiscard")]
    internal static class FunMissclickDropPatch
    {
        private static void Postfix(
            PlayerControllerB __instance,
            ref IEnumerator __result)
        {
            if (AchievementManager.IsUnlocked("fun_missclick"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                __instance != player ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            var item = player.currentlyHeldObjectServer;

            if (!FunMissclickTracker.CanQualify(item))
                return;

            __result = TrackDrop(__result, player, item);
        }

        private static IEnumerator TrackDrop(
     IEnumerator original,
     PlayerControllerB player,
     GrabbableObject item)
        {
            try
            {
                while (original.MoveNext())
                    yield return original.Current;
            }
            finally
            {
                (original as System.IDisposable)?.Dispose();
            }

            if (player != null &&
                !player.isPlayerDead &&
                player.isPlayerControlled &&
                item != null &&
                !item.isHeld)
            {
                FunMissclickTracker.RecordDrop(item);
            }
        }
    }
}