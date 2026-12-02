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
            ScrapWealthTracker.CheckCurrentCredits();
            FunTeleporterTracker.ResetPendingTeleport();
            FunTeleportOperatorTracker.Reset();
            FunInverseSurvivalTracker.ResetRun();
            FunCompanyBellTracker.ResetVisit();
            FunBoomboxTracker.Reset();
            FunEmoteTracker.ResetDay();
            FunStealthTracker.ResetDay();
            FunFlashlightTracker.Reset();
            FunMaskTracker.Reset();
            FunMissclickTracker.Reset();
            FunLadderTracker.ResetDay();
            FunEquipmentTracker.ResetDay();
            FunTeamEmoteTracker.ResetDay();
            LegendaryQuotaTracker.ResetRun();
            LegendaryStreakTracker.ResetRun();
            LegendaryDayTracker.ResetDay();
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
            FunTeleporterTracker.ResetPendingTeleport();
            FunTeleportOperatorTracker.Reset();
            FunInverseSurvivalTracker.InitializeSession();
            FunCompanyBellTracker.ResetVisit();
            FunBoomboxTracker.Reset();
            FunEmoteTracker.ResetDay();
            FunStealthTracker.ResetDay();
            FunFlashlightTracker.Reset();
            FunMaskTracker.Reset();
            FunMissclickTracker.Reset();
            FunLadderTracker.ResetDay();
            FunEquipmentTracker.ResetDay();
            FunTeamEmoteTracker.ResetDay();
            LegendaryQuotaTracker.InitializeSession();
            LegendaryStreakTracker.InitializeSession();
            LegendaryDayTracker.ResetDay();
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
            FunInverseSurvivalTracker.CommitDay();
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
            ScrapWealthTracker.Reset();
            FunTeleporterTracker.ResetPendingTeleport();
            FunTeleportOperatorTracker.Reset();
            FunInverseSurvivalTracker.EndSession();
            FunCompanyBellTracker.ResetVisit();
            FunBoomboxTracker.Reset();
            FunEmoteTracker.ResetDay();
            FunStealthTracker.ResetDay();
            FunFlashlightTracker.Reset();
            FunMaskTracker.Reset();
            FunMissclickTracker.Reset();
            FunLadderTracker.ResetDay();
            FunEquipmentTracker.ResetDay();
            FunTeamEmoteTracker.ResetDay();
            LegendaryQuotaTracker.EndSession();
            LegendaryStreakTracker.EndSession();
            LegendaryDayTracker.ResetDay();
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
            FunInverseSurvivalTracker.BeginDay(__instance.currentLevel);
            FunCompanyBellTracker.ResetVisit();
            FunEmoteTracker.BeginDay(__instance.currentLevel);
            FunStealthTracker.BeginDay(__instance);
            FunLadderTracker.BeginDay(__instance.currentLevel);
            FunEquipmentTracker.BeginDay(__instance.currentLevel);
            FunTeamEmoteTracker.BeginDay(__instance.currentLevel);
            LegendaryQuotaTracker.BeginDay(__instance.currentLevel);
            LegendaryDayTracker.BeginDay(__instance.currentLevel);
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
            LegendaryDayTracker.CaptureDayResult();
            ScrapPickupTracker.ResetDay();
            ScrapInventoryTracker.CaptureDayResult();
            ScrapShipStockTracker.CaptureDayResult();
            FunInverseSurvivalTracker.CaptureDayResult();
            FunEmoteTracker.CaptureDayResult();
            FunStealthTracker.CaptureDayResult();
            FunLadderTracker.ResetDay();
            FunEquipmentTracker.CaptureDayResult();
            FunTeamEmoteTracker.CaptureDayResult();
        }
    }
}