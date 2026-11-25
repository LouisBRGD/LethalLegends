using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    // ============================================================
    // LOCAL PLAYER DEATH
    // ============================================================

    [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
    public static class PlayerDeathPatch
    {
        [HarmonyPrefix]
        private static void Prefix(
            PlayerControllerB __instance,
            out bool __state)
        {
            __state =
                __instance == GameNetworkManager.Instance?.localPlayerController &&
                !__instance.isPlayerDead;
        }

        [HarmonyPostfix]
        [HarmonyPriority(Priority.First)]
        private static void Postfix(
            PlayerControllerB __instance,
            CauseOfDeath causeOfDeath,
            bool __state)
        {
            if (!__state || !__instance.isPlayerDead)
                return;

            DeathResolver.RegisterDeath(causeOfDeath);
        }
    }
}