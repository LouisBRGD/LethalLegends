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

            if (!player.isInElevator)
            {
                ExplorationWeatherTracker.RecordShipExit();
                ExplorationEquipmentTracker.RecordShipPosition(false);
                ExplorationDurationTracker.RecordShipPosition(false);
            }
        }
    }

    // Réinitialisation de la run
    [HarmonyPatch(typeof(StartOfRound), "ResetShip")]
    internal static class ExplorationRunResetPatch
    {
        private static void Postfix()
        {
            ExplorationDurationTracker.ResetDay();
            ExplorationRunTracker.ResetRun();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.ResetDay();
            ExplorationCollectionTracker.ResetRun();
        }
    }

    // Chargement de la sauvegarde
    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class ExplorationSessionStartPatch
    {
        private static void Postfix()
        {
            ExplorationDurationTracker.ResetDay();
            ExplorationRunTracker.InitializeSession();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.ResetDay();
            ExplorationCollectionTracker.InitializeSession();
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
        }
    }

    // Déconnexion
    [HarmonyPatch(typeof(StartOfRound), "OnDestroy")]
    internal static class ExplorationSessionEndPatch
    {
        private static void Postfix()
        {
            ExplorationFacilityTracker.ResetVisit();
            ExplorationDurationTracker.ResetDay();
            ExplorationRunTracker.EndSession();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.ResetDay();
            ExplorationCollectionTracker.EndSession();
        }
    }

    // Initialisation de la journée
    [HarmonyPatch(typeof(StartOfRound), "openingDoorsSequence")]
    internal static class ExplorationDayStartPatch
    {
        private static void Prefix(StartOfRound __instance)
        {
            ExplorationFacilityTracker.ResetVisit();
            ExplorationWeatherTracker.BeginDay(__instance.currentLevel);
            ExplorationDurationTracker.BeginDay(__instance.currentLevel);
            ExplorationEquipmentTracker.BeginDay(__instance.currentLevel);
            ExplorationScrapTracker.BeginDay(__instance.currentLevel);
        }
    }

    // Détection des déplacements hors du vaisseau
    [HarmonyPatch(typeof(PlayerControllerB), "UpdatePlayerPositionRpc")]
    internal static class ExplorationShipExitPatch
    {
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

            if (!inElevator)
            {
                ExplorationWeatherTracker.RecordShipExit();
            }

            ExplorationDurationTracker.RecordShipPosition(inElevator);
            ExplorationEquipmentTracker.RecordShipPosition(inElevator);
        }
    }

    // Fin de journée
    [HarmonyPatch(typeof(StartOfRound), "EndOfGame")]
    internal static class ExplorationDayResultPatch
    {
        private static void Prefix()
        {
            ExplorationWeatherTracker.CaptureDayResult();
            ExplorationFacilityTracker.ResetVisit();
            ExplorationDurationTracker.ResetDay();
            ExplorationEquipmentTracker.ResetDay();
            ExplorationScrapTracker.CaptureDayResult();
        }
    }
}