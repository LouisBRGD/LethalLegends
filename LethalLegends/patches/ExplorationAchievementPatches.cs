using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    // Atterrissage et météo
    [HarmonyPatch(typeof(StartOfRound), "OnShipLandedMiscEvents")]
    internal static class ExplorationLandingPatch
    {
        private static void Postfix(StartOfRound __instance)
        {
            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null)
                return;

            if (!player.isPlayerControlled || player.isPlayerDead)
                return;

            ExplorationTracker.RecordLanding(
                __instance.currentLevel);

            if (TimeOfDay.Instance != null)
            {
                ExplorationWeatherTracker.RecordWeather(
                    TimeOfDay.Instance.currentLevelWeather);
            }

            ExplorationShipExitPatch.RecordPosition(player.isInElevator);
        }
    }

    // Réinitialisation de la run
    [HarmonyPatch(typeof(StartOfRound), "ResetShip")]
    internal static class ExplorationRunResetPatch
    {
        private static void Postfix()
        {
            ExplorationShipExitPatch.Reset();
            ExplorationDurationTracker.ResetDay();
            ExplorationRunTracker.ResetRun();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.ResetDay();
            ExplorationCollectionTracker.ResetRun();
            ScrapPickupTracker.ResetDay();
            ScrapSaleTracker.Reset();
            ScrapQuotaTracker.ResetRun();
            ScrapCollectionTracker.ResetRun();
        }
    }

    // Chargement de la sauvegarde
    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class ExplorationSessionStartPatch
    {
        private static void Postfix()
        {
            ExplorationShipExitPatch.Reset();
            ExplorationDurationTracker.ResetDay();
            ExplorationRunTracker.InitializeSession();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.ResetDay();
            ExplorationCollectionTracker.InitializeSession();
            ScrapPickupTracker.ResetDay();
            ScrapSaleTracker.Reset();
            ScrapCollectionTracker.InitializeSession();
            ScrapQuotaTracker.InitializeSession();
            ScrapWealthTracker.CheckCurrentCredits();
        }
    }

    // Validation de la journée
    [HarmonyPatch(typeof(StartOfRound), "SetShipReadyToLand")]
    internal static class ExplorationDayCompletedPatch
    {
        private static void Postfix()
        {
            ExplorationRunTracker.CommitDay();
            ExplorationScrapTracker.CommitDay();
            ExplorationCollectionTracker.CommitDay();
            ScrapCollectionTracker.CommitDay();
        }
    }

    // Déconnexion
    [HarmonyPatch(typeof(StartOfRound), "OnDestroy")]
    internal static class ExplorationSessionEndPatch
    {
        private static void Postfix()
        {
            ExplorationShipExitPatch.Reset();
            ExplorationFacilityTracker.ResetVisit();
            ExplorationDurationTracker.ResetDay();
            ExplorationRunTracker.EndSession();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.ResetDay();
            ExplorationCollectionTracker.EndSession();
            ScrapPickupTracker.ResetDay();
            ScrapSaleTracker.Reset();
            ScrapCollectionTracker.EndSession();
            ScrapQuotaTracker.EndSession();
        }
    }

    // Initialisation de la journée
    [HarmonyPatch(typeof(StartOfRound), "openingDoorsSequence")]
    internal static class ExplorationDayStartPatch
    {
        private static void Prefix(StartOfRound __instance)
        {
            ExplorationShipExitPatch.Reset();
            ExplorationFacilityTracker.ResetVisit();
            ExplorationWeatherTracker.BeginDay(__instance.currentLevel);
            ExplorationDurationTracker.BeginDay(__instance.currentLevel);
            ExplorationEquipmentTracker.BeginDay(__instance.currentLevel);
            ExplorationScrapTracker.BeginDay(__instance.currentLevel);
            ScrapPickupTracker.BeginDay(__instance.currentLevel);
            ScrapSaleTracker.Reset();
        }
    }

    // Détection des déplacements hors du vaisseau
    [HarmonyPatch(typeof(PlayerControllerB), "UpdatePlayerPositionRpc")]
    internal static class ExplorationShipExitPatch
    {
        private static bool? lastInElevator;

        public static void Reset()
        {
            lastInElevator = null;
        }

        public static void RecordPosition(bool inElevator)
        {
            if (lastInElevator == inElevator)
                return;

            lastInElevator = inElevator;

            if (!inElevator)
            {
                ExplorationWeatherTracker.RecordShipExit();
            }

            ExplorationDurationTracker.RecordShipPosition(inElevator);
            ExplorationEquipmentTracker.RecordShipPosition(inElevator);
        }

        private static void Prefix(
            PlayerControllerB __instance,
            bool inElevator)
        {
            if (__instance !=
                GameNetworkManager.Instance?.localPlayerController)
                return;

            if (__instance.isPlayerDead ||
                !__instance.isPlayerControlled)
                return;

            var round = StartOfRound.Instance;

            if (round == null ||
                round.inShipPhase ||
                round.shipIsLeaving)
                return;

            RecordPosition(inElevator);
        }
    }

    // Fin de journée
    [HarmonyPatch(typeof(StartOfRound), "EndOfGame")]
    internal static class ExplorationDayResultPatch
    {
        private static void Prefix()
        {
            ExplorationShipExitPatch.Reset();
            ExplorationWeatherTracker.CaptureDayResult();
            ExplorationFacilityTracker.ResetVisit();
            ExplorationDurationTracker.ResetDay();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.CaptureDayResult();
            ScrapPickupTracker.ResetDay();
            ScrapInventoryTracker.CaptureDayResult();
            ScrapShipStockTracker.CaptureDayResult();
        }
    }
}