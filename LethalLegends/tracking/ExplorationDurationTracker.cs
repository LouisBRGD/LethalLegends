using UnityEngine;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationDurationTracker
    {
        private const float LocataireDuration = 300f;
        private const float AirbnbDuration = 600f;
        private const float RandonneurDuration = 600f;

        private const float LateReturnThreshold = 0.9f;

        private static float? facilityEntryTime;
        private static float? shipExitTime;

        private static bool dayActive;

        // ====================================================
        // DAY
        // ====================================================

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (level == null ||
                !level.spawnEnemiesAndScrap ||
                !level.planetHasTime)
                return;

            dayActive = true;
        }

        // ====================================================
        // FACILITY
        // ====================================================

        public static void RecordFacilityEntry()
        {
            if (!dayActive)
                return;

            facilityEntryTime = Time.realtimeSinceStartup;
        }

        public static void RecordFacilityExit()
        {
            if (!dayActive || !facilityEntryTime.HasValue)
                return;

            float duration =
                Time.realtimeSinceStartup -
                facilityEntryTime.Value;

            facilityEntryTime = null;

            if (duration >= LocataireDuration)
            {
                AchievementManager.Unlock(
                    "exploration_locataire");
            }

            if (duration >= AirbnbDuration)
            {
                AchievementManager.Unlock(
                    "exploration_airbnb");
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][DURATION] " +
                $"Facility duration={duration:F1}s");
        }

        // ====================================================
        // SHIP
        // ====================================================

        public static void RecordShipPosition(bool inElevator)
        {
            if (!dayActive)
                return;

            if (!inElevator)
            {
                if (!shipExitTime.HasValue)
                {
                    shipExitTime = Time.realtimeSinceStartup;

                    LethalLegendsPlugin.Log.LogDebug(
                        "[EXPLORATION][DURATION] Ship exited");
                }

                return;
            }

            if (!shipExitTime.HasValue)
                return;

            float duration =
                Time.realtimeSinceStartup -
                shipExitTime.Value;

            shipExitTime = null;

            if (duration >= RandonneurDuration)
            {
                AchievementManager.Unlock(
                    "exploration_randonneur");
            }

            CheckLateReturn();

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][DURATION] " +
                $"Outside ship duration={duration:F1}s");
        }

        // ====================================================
        // LATE RETURN
        // ====================================================

        private static void CheckLateReturn()
        {
            var timeOfDay = TimeOfDay.Instance;
            var round = StartOfRound.Instance;

            if (timeOfDay == null ||
                round == null ||
                round.shipIsLeaving ||
                round.inShipPhase)
                return;

            float normalizedTime =
                timeOfDay.normalizedTimeOfDay;

            if (normalizedTime >= LateReturnThreshold &&
                normalizedTime <
                    timeOfDay.shipLeaveAutomaticallyTime)
            {
                AchievementManager.Unlock(
                    "exploration_mission_impossible");
            }
        }

        // ====================================================
        // RESET
        // ====================================================

        public static void ResetFacilityVisit()
        {
            facilityEntryTime = null;
        }

        public static void RecordDeath()
        {
            facilityEntryTime = null;
            shipExitTime = null;
        }

        public static void ResetDay()
        {
            facilityEntryTime = null;
            shipExitTime = null;
            dayActive = false;
        }
    }
}