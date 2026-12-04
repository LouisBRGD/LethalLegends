using UnityEngine;

namespace LethalLegends.Tracking
{
    public static class DeathResolver
    {
        private static bool pendingDeath;
        private static string? specificDeathType;
        private static string genericDeathType = "";
        private static int deathFrame;
        private static int specificDeathPriority;

        // ============================================================
        // DEATH PRIORITIES
        // ============================================================

        public const int GenericPriority = 10;
        public const int SpecificPriority = 100;

        // ============================================================
        // DEATH REGISTRATION
        // ============================================================

        public static void RegisterDeath(CauseOfDeath causeOfDeath)
        {
            ResolvePendingDeath();

            pendingDeath = true;
            specificDeathType = null;
            specificDeathPriority = 0;
            genericDeathType = causeOfDeath.ToString();
            deathFrame = Time.frameCount;
        }

        // ============================================================
        // SPECIFIC DEATH IDENTIFICATION
        // ============================================================

        public static void ReportDeathType(
            string deathType,
            int priority = SpecificPriority)
        {
            if (!pendingDeath)
                return;

            if (specificDeathType == deathType)
            {
                if (priority > specificDeathPriority)
                    specificDeathPriority = priority;

                return;
            }

            if (specificDeathType != null)
            {
                if (priority <= specificDeathPriority)
                {
                    return;
                }
            }

            specificDeathType = deathType;
            specificDeathPriority = priority;
        }

        // ============================================================
        // DEATH RESOLUTION
        // ============================================================

        public static void Tick()
        {
            if (!pendingDeath)
                return;

            if (Time.frameCount <= deathFrame)
                return;

            ResolvePendingDeath();
        }

        public static void ResolvePendingDeath()
        {
            if (!pendingDeath)
                return;

            bool isSpecific = specificDeathType != null;

            string resolvedType =
                specificDeathType ?? $"unknown.{genericDeathType}";

            pendingDeath = false;
            specificDeathType = null;
            specificDeathPriority = 0;

            DeathTracker.RecordDeath(resolvedType, isSpecific);
        }
    }
}