using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(
        typeof(Terminal),
        "LoadNewNodeIfAffordable")]
    internal static class ScrapPurchasePatch
    {
        private static void Prefix(
            Terminal __instance,
            TerminalNode node,
            out (bool valid, int credits, int items) __state)
        {
            __state = default;

            if (node == null ||
                node.isConfirmationNode ||
                node.buyItemIndex == -1)
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                !player.inTerminalMenu)
                return;

            __state = (true, __instance.groupCredits, __instance.numberOfItemsInDropship);
        }

        private static void Postfix(
            Terminal __instance,
            TerminalNode node,
            (bool valid, int credits, int items) __state)
        {
            if (!__state.valid)
                return;

            int purchasedAmount =
                __instance.numberOfItemsInDropship -
                __state.items;

            if (purchasedAmount <= 0)
                return;

            int creditsSpent = System.Math.Max(
                0,
                __state.credits - __instance.groupCredits
            );

            string itemName = string.Empty;

            int itemIndex = node.buyItemIndex;

            if (itemIndex >= 0 &&
                __instance.buyableItemsList != null &&
                itemIndex < __instance.buyableItemsList.Length)
            {
                var item = __instance.buyableItemsList[itemIndex];

                if (item != null)
                    itemName = item.itemName;
            }

            ScrapPurchaseTracker.RecordPurchase(purchasedAmount, creditsSpent, itemName);
            ScrapWealthTracker.CheckCredits(__instance.groupCredits);
        }
    }

    [HarmonyPatch(typeof(Terminal), "SyncGroupCreditsClientRpc")]
    internal static class ScrapCreditsSyncPatch
    {
        private static void Postfix(Terminal __instance)
        {
            ScrapWealthTracker.CheckCredits(
                __instance.groupCredits
            );
        }
    }

    [HarmonyPatch(typeof(Terminal), "SyncTerminalValuesClientRpc")]
    internal static class ScrapInitialCreditsPatch
    {
        private static void Postfix(Terminal __instance)
        {
            ScrapWealthTracker.CheckCredits(
                __instance.groupCredits
            );
        }
    }

    [HarmonyPatch(typeof(Terminal), "BuyVehicleClientRpc")]
    internal static class ScrapVehicleCreditsPatch
    {
        private static void Postfix(Terminal __instance)
        {
            ScrapWealthTracker.CheckCredits(
                __instance.groupCredits
            );
        }
    }

    [HarmonyPatch(typeof(StartOfRound), "ChangeLevelClientRpc")]
    internal static class ScrapRouteCreditsPatch
    {
        private static void Postfix()
        {
            ScrapWealthTracker.CheckCurrentCredits();
        }
    }

    [HarmonyPatch(typeof(StartOfRound), "BuyShipUnlockableClientRpc")]
    internal static class ScrapDecorationCreditsPatch
    {
        private static void Postfix()
        {
            ScrapWealthTracker.CheckCurrentCredits();
        }
    }
}