using HarmonyLib;
using LethalLegends.Achievements;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(SprayPaintItem), "TrySpraying")]
    internal static class FunSprayPaintPatch
    {
        private static void Postfix(
            SprayPaintItem __instance,
            bool __result)
        {
            if (!__result ||
                !__instance.IsOwner ||
                __instance.isWeedKillerSprayBottle ||
                AchievementManager.IsUnlocked("fun_les_fleches"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                __instance.playerHeldBy != player)
                return;

            AchievementManager.Unlock("fun_les_fleches");
        }
    }
}