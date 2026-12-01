using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB), "PerformEmote")]
    internal static class FunEmotePatch
    {
        private static void Prefix(
            PlayerControllerB __instance,
            float ___timeSinceStartingEmote,
            out bool __state)
        {
            __state =
                __instance ==
                GameNetworkManager.Instance?.localPlayerController &&
                !__instance.isPlayerDead &&
                __instance.isPlayerControlled &&
                ___timeSinceStartingEmote >= 0.5f;
        }

        private static void Postfix(
            PlayerControllerB __instance,
            int emoteID,
            float ___timeSinceStartingEmote,
            bool __state)
        {
            if (!__state ||
                !__instance.performingEmote ||
                ___timeSinceStartingEmote != 0f)
                return;

            FunEmoteTracker.RecordEmote(__instance, emoteID);
        }
    }
}