using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(GrabbableObject), "ActivateItemRpc")]
    internal static class FunRemoteEquipmentUsePatch
    {
        private static void Prefix(
            GrabbableObject __instance,
            bool buttonDown)
        {
            if (!buttonDown ||
                __instance.IsOwner ||
                AchievementManager.IsUnlocked("fun_gign"))
                return;

            if (__instance.NetworkManager == null ||
                !__instance.NetworkManager.IsListening)
                return;

            var player = __instance.playerHeldBy;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            FunEquipmentTracker.RecordUse(player, __instance);
        }
    }
}