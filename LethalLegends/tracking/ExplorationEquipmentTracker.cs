using GameNetcodeStuff;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationEquipmentTracker
    {
        private static bool dayActive;
        private static bool firstEntryDone;
        private static bool equipmentUsed;

        private static bool outsideShip;
        private static bool pickedUpScrap;
        private static bool exploredFacility;

        private static bool insideFacility;
        private static bool flashlightUsed;

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (level == null ||
                !level.spawnEnemiesAndScrap ||
                !level.planetHasTime)
                return;

            dayActive = true;

            var player = GameNetworkManager.Instance?.localPlayerController;

            if (player != null)
                equipmentUsed = HasActiveEquipment(player);
        }

        public static void RecordShipPosition(bool inElevator)
        {
            if (!dayActive)
                return;

            if (!inElevator)
            {
                if (outsideShip)
                    return;

                outsideShip = true;
                pickedUpScrap = false;
                exploredFacility = false;

                return;
            }

            if (!outsideShip)
                return;

            if (exploredFacility && !pickedUpScrap)
                AchievementManager.Unlock("exploration_reperage");

            outsideShip = false;
            pickedUpScrap = false;
            exploredFacility = false;

            ResetFacilityVisit();
        }

        public static void RecordFacilityEntry()
        {
            if (!dayActive)
                return;

            var player = GameNetworkManager.Instance?.localPlayerController;

            if (player == null || player.isPlayerDead)
                return;

            if (!firstEntryDone)
            {
                firstEntryDone = true;

                if (!equipmentUsed && !HasActiveEquipment(player))
                    AchievementManager.Unlock("exploration_naturiste");
            }

            insideFacility = true;
            flashlightUsed = HasActiveFlashlight(player);
        }

        public static void RecordFacilityExit()
        {
            if (!dayActive || !insideFacility)
                return;

            if (!flashlightUsed)
                AchievementManager.Unlock("exploration_dardevil");

            if (outsideShip)
                exploredFacility = true;

            ResetFacilityVisit();
        }

        public static void RecordScrapPickup()
        {
            if (!dayActive || !outsideShip)
                return;

            pickedUpScrap = true;
        }

        public static void RecordEquipmentUse()
        {
            if (!dayActive || firstEntryDone)
                return;

            equipmentUsed = true;
        }

        public static void RecordFlashlightUse()
        {
            if (!dayActive)
                return;

            RecordEquipmentUse();

            if (insideFacility)
                flashlightUsed = true;
        }

        private static bool HasActiveEquipment(PlayerControllerB player)
        {
            foreach (var item in player.ItemSlots)
            {
                if (item != null && item.isBeingUsed)
                    return true;
            }

            return player.ItemOnlySlot != null &&
                   player.ItemOnlySlot.isBeingUsed;
        }

        private static bool HasActiveFlashlight(PlayerControllerB player)
        {
            foreach (var item in player.ItemSlots)
            {
                if (item is FlashlightItem flashlight &&
                    flashlight.isBeingUsed)
                    return true;
            }

            return player.ItemOnlySlot is FlashlightItem extraFlashlight &&
                   extraFlashlight.isBeingUsed;
        }

        public static void ResetFacilityVisit()
        {
            insideFacility = false;
            flashlightUsed = false;
        }

        public static void RecordDeath()
        {
            outsideShip = false;
            pickedUpScrap = false;
            exploredFacility = false;

            // Pas de nouvelle tentative Naturiste après une mort.
            firstEntryDone = true;

            ResetFacilityVisit();
        }

        public static void ResetDay()
        {
            dayActive = false;
            firstEntryDone = false;
            equipmentUsed = false;

            outsideShip = false;
            pickedUpScrap = false;
            exploredFacility = false;

            ResetFacilityVisit();
        }
    }
}