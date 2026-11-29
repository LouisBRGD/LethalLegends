using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB), "SetItemInElevator")]
    internal static class ExplorationScrapDeliveryPatch
    {
        private static void Prefix(
            GrabbableObject gObject,
            out bool __state)
        {
            __state = gObject != null &&
                      gObject.isInShipRoom;
        }

        private static void Postfix(
            PlayerControllerB __instance,
            GrabbableObject gObject,
            bool __state)
        {
            if (gObject == null ||
                !gObject.itemProperties.isScrap ||
                gObject.scrapPersistedThroughRounds)
                return;

            bool isInShip = gObject.isInShipRoom;

            if (__state == isInShip)
                return;

            if (!isInShip)
            {
                ExplorationScrapTracker.RecordRemoval(gObject);
                return;
            }

            if (__instance != GameNetworkManager
                .Instance?.localPlayerController)
                return;

            if (__instance.isPlayerDead)
                return;

            ExplorationScrapTracker.RecordDelivery(gObject);
        }
    }

    [HarmonyPatch(typeof(TimeOfDay), "SetNewProfitQuota")]
    internal static class ExplorationHostQuotaPatch
    {
        private static void Prefix(
            TimeOfDay __instance,
            out int __state)
        {
            __state = __instance.timesFulfilledQuota;
        }

        private static void Postfix(
            TimeOfDay __instance,
            int __state)
        {
            if (!__instance.IsServer ||
                __instance.timesFulfilledQuota <= __state)
                return;

            ExplorationCollectionTracker.RecordCompletedQuota(
                __instance.timesFulfilledQuota);
        }
    }

    [HarmonyPatch(typeof(TimeOfDay), "SyncNewProfitQuotaClientRpc")]
    internal static class ExplorationClientQuotaPatch
    {
        private static void Prefix(
            TimeOfDay __instance,
            out int __state)
        {
            __state = __instance.timesFulfilledQuota;
        }

        private static void Postfix(
            TimeOfDay __instance,
            int __state)
        {
            if (__instance.IsServer ||
                __instance.timesFulfilledQuota <= __state)
                return;

            ExplorationCollectionTracker.RecordCompletedQuota(
                __instance.timesFulfilledQuota);
        }
    }
}