using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunMaskTracker
    {
        private const float RequiredDuration = 3f;

        private static HauntedMaskItem? activeMask;
        private static float startedAt;

        public static void BeginHold(HauntedMaskItem mask)
        {
            if (activeMask == mask)
                return;

            activeMask = mask;
            startedAt = Time.realtimeSinceStartup;
        }

        public static void EndHold(HauntedMaskItem mask)
        {
            if (activeMask != mask)
                return;

            bool qualified =
                Time.realtimeSinceStartup - startedAt
                >= RequiredDuration;

            Reset();

            if (qualified)
                AchievementManager.Unlock(
                    "fun_selection_naturelle");
        }

        public static void Cancel(HauntedMaskItem mask)
        {
            if (activeMask == mask)
                Reset();
        }

        public static void Reset()
        {
            activeMask = null;
            startedAt = 0f;
        }
    }
}