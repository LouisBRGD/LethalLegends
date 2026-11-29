using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(
        typeof(DepositItemsDesk),
        "PlaceItemOnCounter")]
    internal static class ScrapDepositPatch
    {
        private static void Prefix(
            PlayerControllerB playerWhoTriggered,
            out GrabbableObject? __state)
        {
            __state = null;

            var localPlayer = GameNetworkManager.Instance?
                .localPlayerController;

            if (localPlayer == null ||
                playerWhoTriggered != localPlayer ||
                localPlayer.isPlayerDead ||
                !localPlayer.isPlayerControlled)
                return;

            var item = localPlayer.currentlyHeldObjectServer;

            if (item == null ||
                !item.itemProperties.isScrap)
                return;

            __state = item;
        }

        private static void Postfix(
            PlayerControllerB playerWhoTriggered,
            GrabbableObject? __state)
        {
            if (__state == null)
                return;

            if (playerWhoTriggered.currentlyHeldObjectServer
                == __state)
                return;

            ScrapSaleTracker.RecordDeposit(__state);
        }
    }

    [HarmonyPatch(
        typeof(DepositItemsDesk),
        "SellAndDisplayItemProfits")]
    internal static class ScrapSalePatch
    {
        private static void Prefix(
    DepositItemsDesk __instance)
        {
            if (!ScrapSaleTracker.HasPendingScrap)
                return;

            var round = StartOfRound.Instance;

            if (round == null ||
                __instance.deskObjectsContainer == null)
                return;

            var soldItems = __instance.deskObjectsContainer
                .GetComponentsInChildren<GrabbableObject>();

            ScrapSaleTracker.RecordSale(
                soldItems,
                round.companyBuyingRate
            );
        }

        private static void Postfix(int newGroupCredits)
        {
            ScrapWealthTracker.CheckCredits(newGroupCredits);

            var timeOfDay = TimeOfDay.Instance;

            if (timeOfDay == null)
                return;

            ScrapQuotaTracker.CheckQuotaFulfillment(
                timeOfDay.profitQuota,
                timeOfDay.quotaFulfilled
            );
        }
    }
}