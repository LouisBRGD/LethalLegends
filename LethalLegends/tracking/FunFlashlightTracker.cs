using System.Collections.Generic;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunFlashlightTracker
    {
        private const int RequiredToggles = 20;
        private const float TimeWindow = 10f;

        private static readonly Queue<float> ToggleTimes =
            new(RequiredToggles);

        private static FlashlightItem? trackedFlashlight;
        private static bool lastState;

        public static void RecordToggle(
            FlashlightItem flashlight,
            bool isOn)
        {
            if (AchievementManager.IsUnlocked("fun_versailles"))
                return;

            if (trackedFlashlight != flashlight)
            {
                Reset();
                trackedFlashlight = flashlight;
            }
            else if (lastState == isOn)
            {
                ToggleTimes.Clear();
            }

            lastState = isOn;

            float now = Time.realtimeSinceStartup;

            while (ToggleTimes.Count > 0 &&
                   now - ToggleTimes.Peek() > TimeWindow)
            {
                ToggleTimes.Dequeue();
            }

            ToggleTimes.Enqueue(now);

            if (ToggleTimes.Count >= RequiredToggles)
            {
                AchievementManager.Unlock("fun_versailles");
                Reset();
            }
        }

        public static void Reset()
        {
            ToggleTimes.Clear();
            trackedFlashlight = null;
            lastState = false;
        }
    }
}