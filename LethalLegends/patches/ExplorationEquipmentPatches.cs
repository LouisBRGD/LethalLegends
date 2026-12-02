using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    // ====================================================
    // FLASHLIGHT USE
    // ====================================================

    [HarmonyPatch(typeof(FlashlightItem), "SwitchFlashlight")]
    internal static class ExplorationFlashlightPatch
    {
        private static void Postfix(
            FlashlightItem __instance,
            bool on)
        {
            if (!on || !__instance.isBeingUsed)
                return;

            var player = GameNetworkManager
                .Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                __instance.playerHeldBy != player)
                return;

            ExplorationEquipmentTracker.RecordFlashlightUse();
        }
    }

    // ====================================================
    // SCRAP PICKUP
    // ====================================================

    [HarmonyPatch(typeof(GrabbableObject), "GrabItemOnClient")]
    internal static class ExplorationScrapPickupPatch
    {
        private static void Postfix(GrabbableObject __instance)
        {
            if (!__instance.IsOwner ||
                !__instance.itemProperties.isScrap)
                return;

            var player = GameNetworkManager
                .Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                __instance.playerHeldBy != player)
                return;

            ExplorationEquipmentTracker.RecordScrapPickup();
            ScrapPickupTracker.RecordPickup(__instance);
            ScrapInventoryTracker.CheckInventory(player);
        }
    }

    // ====================================================
    // EQUIPMENT USE
    // ====================================================

    [HarmonyPatch(typeof(GrabbableObject), "UseItemBatteries")]
    internal static class ExplorationEquipmentUsePatch
    {
        private static void Postfix(
     GrabbableObject __instance,
     bool buttonDown,
     bool __result)
        {
            if (!__result ||
                !buttonDown ||
                !__instance.IsOwner)
                return;

            var player = GameNetworkManager
                .Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                __instance.playerHeldBy != player)
                return;

            if (LegendaryDayTracker.NeedsWeaponTracking &&
                (__instance is Shovel ||
                 __instance is KnifeItem ||
                 __instance is StunGrenadeItem))
            {
                LegendaryDayTracker.RecordWeaponUse();
            }

            ExplorationEquipmentTracker.RecordEquipmentUse();
            FunEquipmentTracker.RecordUse(player, __instance);
        }
    }
}