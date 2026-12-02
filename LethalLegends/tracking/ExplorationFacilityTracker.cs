using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationFacilityTracker
    {
        private static int? entryEntranceId;
        private static bool tookDamageInside;

        public static void RecordTeleport(
            int entranceId,
            bool entering)
        {
            if (entranceId != 0)
            {
                RecordFireExitUse();
            }

            if (entering)
            {
                RecordEntry(entranceId);
            }
            else
            {
                RecordExit(entranceId);
            }
        }

        private static void RecordEntry(int entranceId)
        {
            LegendaryDayTracker.RecordFacilityEntry();
            ExplorationDurationTracker.RecordFacilityEntry();
            ExplorationEquipmentTracker.RecordFacilityEntry();
            entryEntranceId = entranceId;
            tookDamageInside = false;

            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalFacilityEntries);

            if (total >= 1)
            {
                AchievementManager.Unlock(
                    "exploration_visiteur");
            }

            if (total >= 50)
            {
                AchievementManager.Unlock(
                    "exploration_explorateur_aguerri");
            }

            if (total >= 500)
            {
                AchievementManager.Unlock(
                    "exploration_company_enjoyer");
            }

            if (entranceId == 0)
            {
                AchievementManager.Unlock(
                    "exploration_premier_jour");
            }
            else
            {
                AchievementManager.Unlock(
                    "exploration_habitue");
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][FACILITY] Entry | " +
                $"Entrance={entranceId} | Total={total}");
        }

        private static void RecordExit(int entranceId)
        {
            ExplorationDurationTracker.RecordFacilityExit();
            ExplorationEquipmentTracker.RecordFacilityExit();
            LegendaryDayTracker.RecordFacilityExit();

            if (entryEntranceId.HasValue)
            {
                if (entryEntranceId.Value != entranceId)
                {
                    AchievementManager.Unlock(
                        "exploration_passe_partout");
                }

                if (entryEntranceId.Value != 0 &&
                    entranceId == 0 &&
                    !tookDamageInside)
                {
                    AchievementManager.Unlock(
                        "exploration_par_derriere");
                }
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][FACILITY] Exit | " +
                $"Entry={entryEntranceId} | " +
                $"Exit={entranceId} | " +
                $"TookDamage={tookDamageInside}");

            ResetVisit();
        }

        private static void RecordFireExitUse()
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalFireExitUses);

            if (total >= 1)
            {
                AchievementManager.Unlock(
                    "exploration_prudent");
            }

            if (total >= 25)
            {
                AchievementManager.Unlock(
                    "exploration_pompier");
            }

            if (total >= 100)
            {
                AchievementManager.Unlock(
                    "exploration_magicien");
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][FACILITY] " +
                $"Fire exit uses={total}");
        }

        public static void RecordDamage()
        {
            if (!entryEntranceId.HasValue)
                return;

            tookDamageInside = true;
        }

        public static void ResetVisit()
        {
            entryEntranceId = null;
            tookDamageInside = false;

            ExplorationDurationTracker.ResetFacilityVisit();
            ExplorationEquipmentTracker.ResetFacilityVisit();
        }
    }
}