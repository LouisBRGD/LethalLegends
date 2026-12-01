using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunMissclickTracker
    {
        private const float MaxDuration = 1f;

        private static GrabbableObject? lastPickedItem;
        private static float pickedAt;

        public static void RecordPickup(GrabbableObject item)
        {
            lastPickedItem = item;
            pickedAt = Time.realtimeSinceStartup;
        }
        public static bool CanQualify(GrabbableObject item)
        {
            return item != null &&
                   lastPickedItem == item &&
                   Time.realtimeSinceStartup - pickedAt < MaxDuration;
        }
        public static void RecordDrop(GrabbableObject item)
        {
            bool qualified = CanQualify(item);

            Reset();

            if (qualified)
                AchievementManager.Unlock("fun_missclick");
        }

        public static void Reset()
        {
            lastPickedItem = null;
            pickedAt = 0f;
        }
    }
}