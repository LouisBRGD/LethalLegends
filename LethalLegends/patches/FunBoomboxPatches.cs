using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(BoomboxItem), "StartMusic")]
    internal static class FunBoomboxMusicPatch
    {
        private static void Postfix(
            BoomboxItem __instance,
            bool startMusic)
        {
            FunBoomboxTracker.RecordStop(__instance);

            if (!startMusic ||
                !__instance.isPlayingMusic ||
                !__instance.IsOwner)
                return;

            var localPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            if (localPlayer == null ||
                localPlayer.isPlayerDead ||
                !localPlayer.isPlayerControlled ||
                __instance.playerHeldBy != localPlayer)
                return;

            FunBoomboxTracker.RecordStart(__instance);
        }
    }
}