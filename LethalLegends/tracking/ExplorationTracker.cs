using System;
using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationTracker
    {
        private static readonly Dictionary<string, string>
            MoonAchievements = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Experimentation", "exploration_rat_de_laboratoire" },
            { "Assurance", "exploration_assurance_tous_risques" },
            { "Vow", "exploration_junggler" },
            { "Offense", "exploration_offense" },
            { "March", "exploration_martien" },
            { "Adamance", "exploration_intransigeant" },
            { "Rend", "exploration_rends_l_argent" },
            { "Dine", "exploration_amateur_de_manoirs" },
            { "Titan", "exploration_gout_de_luxe" },
            { "Artifice", "exploration_14_juillet" },
            { "Embrion", "exploration_baby_boss" }
        };

        private static HashSet<string>? visitedMoons;

        // ========================================================
        // LANDINGS
        // ========================================================

        public static void RecordLanding(SelectableLevel level)
        {
            if (level == null)
                return;

            if (!level.spawnEnemiesAndScrap || !level.planetHasTime)
                return;

            string moonName = GetMoonName(level);

            if (string.IsNullOrEmpty(moonName))
                return;

            long totalLandings = AchievementProgressManager.Increment(
                ProgressKeys.TotalLandings
            );

            CheckLandingAchievements(totalLandings);
            ExplorationRunTracker.RecordLanding(moonName);

            if (MoonAchievements.TryGetValue(
                moonName, out string achievementId))
            {
                AchievementManager.Unlock(achievementId);

                RecordUniqueMoon(moonName);
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][LANDING] Moon={moonName} | " +
                $"Total={totalLandings}"
            );
        }

        // ========================================================
        // MOON IDENTIFICATION
        // ========================================================

        private static string GetMoonName(SelectableLevel level)
        {
            string name = level.PlanetName;

            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            name = name.Trim();

            int index = 0;

            while (index < name.Length && char.IsDigit(name[index]))
            {
                index++;
            }

            return name.Substring(index).Trim();
        }

        // ========================================================
        // LANDING ACHIEVEMENTS
        // ========================================================

        private static void CheckLandingAchievements(long total)
        {
            if (total >= 1)
                AchievementManager.Unlock("exploration_astronaute");

            if (total >= 10)
                AchievementManager.Unlock("exploration_voyageur_spatial");

            if (total >= 100)
                AchievementManager.Unlock("exploration_neil_armstrong");
        }

        // ========================================================
        // PERMANENT MOON COLLECTION
        // ========================================================

        private static void RecordUniqueMoon(string moonName)
        {
            if (visitedMoons == null)
            {
                visitedMoons = new HashSet<string>(
                    AchievementProgressManager.GetCollection(
                        ProgressKeys.UniqueMoonsVisited
                    ),
                    StringComparer.OrdinalIgnoreCase
                );
            }

            if (visitedMoons.Add(moonName))
            {
                AchievementProgressManager.SetValue(
                    ProgressKeys.UniqueMoonsVisited,
                    string.Join(",", visitedMoons)
                );

                AchievementProgressManager.SetCounter(
                    ProgressKeys.UniqueMoonsVisitedCount,
                    visitedMoons.Count
                );

                LethalLegendsPlugin.Log.LogDebug(
                    $"[EXPLORATION][MOONS] " +
                    $"{visitedMoons.Count}/{MoonAchievements.Count}"
                );
            }

            if (visitedMoons.IsSupersetOf(MoonAchievements.Keys))
            {
                AchievementManager.Unlock(
                    "exploration_globe_trotter"
                );
            }
        }
    }
}