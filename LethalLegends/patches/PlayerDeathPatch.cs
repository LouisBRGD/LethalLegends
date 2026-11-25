
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
    public static class PlayerDeathPatch
    {
        [HarmonyPostfix]
        private static void OnPlayerDeath(
            PlayerControllerB __instance,
            CauseOfDeath causeOfDeath)
        {
            if (!__instance.isPlayerDead)
                return;

            if (GameNetworkManager.Instance == null)
                return;

            if (__instance != GameNetworkManager.Instance.localPlayerController)
                return;

            LethalLegendsPlugin.Log.LogInfo(
                $"[DEATH] Joueur local mort | Cause : {causeOfDeath}"
            );

            AchievementManager.Unlock("first_death");
        }
    }
}
