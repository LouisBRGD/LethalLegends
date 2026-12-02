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
            FunTeamEmoteTracker.RecordEmote(__instance, emoteID);
        }
    }

    [HarmonyPatch(typeof(PlayerControllerB), "KillPlayerClientRpc")]
    internal static class FunTeamEmoteDeathPatch
    {
        private static void Postfix(int playerId)
        {
            var players = StartOfRound.Instance?.allPlayerScripts;

            if (players == null ||
                playerId < 0 ||
                playerId >= players.Length)
                return;

            var player = players[playerId];

            if (player == null || !player.isPlayerDead)
                return;

            FunTeamEmoteTracker.RecordDeath(player);
        }
    }
}