using System;
using System.Collections.Generic;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    public static class ExplorationWeatherTracker
    {
        private static readonly HashSet<string> PaidMoons =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Rend",
                "Dine",
                "Titan",
                "Artifice",
                "Embrion"
            };

        private static HashSet<string>? survivedPaidMoons;

        private static string? currentMoon;
        private static bool dayActive;
        private static bool isEclipsed;
        private static bool leftShip;
        private static bool diedDuringDay;
        private static bool survivedDay;
        private static bool dayEnded;

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (level == null ||
                !level.spawnEnemiesAndScrap ||
                !level.planetHasTime)
                return;

            currentMoon = level.PlanetName
                .Trim()
                .TrimStart('0', '1', '2', '3', '4',
                           '5', '6', '7', '8', '9')
                .Trim();

            dayActive = true;
        }

        public static void RecordWeather(LevelWeatherType weather)
        {
            if (!dayActive)
                return;

            isEclipsed = weather == LevelWeatherType.Eclipsed;

            switch (weather)
            {
                case LevelWeatherType.Rainy:
                    AchievementManager.Unlock(
                        "exploration_impermeable");
                    break;

                case LevelWeatherType.Foggy:
                    AchievementManager.Unlock(
                        "exploration_la_tete_dans_les_nuages");
                    break;

                case LevelWeatherType.Stormy:
                    AchievementManager.Unlock(
                        "exploration_pikachu");
                    break;

                case LevelWeatherType.Eclipsed:
                    AchievementManager.Unlock(
                        "exploration_soleil_noir");
                    break;

                case LevelWeatherType.Flooded:
                    AchievementManager.Unlock(
                        "exploration_tsunami");
                    break;
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][WEATHER] " +
                $"Moon={currentMoon} | Weather={weather}");
        }

        public static void RecordShipExit()
        {
            if (!dayActive || dayEnded || leftShip)
                return;

            leftShip = true;

            LethalLegendsPlugin.Log.LogDebug(
                "[EXPLORATION][WEATHER] Player left ship");
        }

        public static void RecordDeath()
        {
            if (dayActive)
                diedDuringDay = true;
        }

        public static void CaptureDayResult()
        {
            if (!dayActive || dayEnded)
                return;

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            dayEnded = true;

            survivedDay = player != null &&
                          !player.isPlayerDead &&
                          !diedDuringDay;

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][WEATHER] Day ended | " +
                $"Survived={survivedDay} | " +
                $"Eclipsed={isEclipsed} | " +
                $"LeftShip={leftShip}");
        }

        public static void CommitDay()
        {
            if (!dayActive || !dayEnded)
                return;

            if (survivedDay)
            {
                if (isEclipsed)
                {
                    RecordEclipseSurvived();

                    if (leftShip)
                    {
                        AchievementManager.Unlock(
                            "exploration_fearless");
                    }
                }

                if (currentMoon != null &&
                    PaidMoons.Contains(currentMoon))
                {
                    RecordPaidMoonSurvived(currentMoon);
                }
            }

            ResetDay();
        }

        private static void RecordEclipseSurvived()
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.EclipsedDaysSurvived);

            if (total >= 3)
            {
                AchievementManager.Unlock(
                    "exploration_shadow_walker");
            }

            ExplorationRunTracker.RecordEclipseSurvived();

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][WEATHER] " +
                $"Eclipses survived={total}");
        }

        private static void RecordPaidMoonSurvived(string moon)
        {
            survivedPaidMoons ??= new HashSet<string>(
                AchievementProgressManager.GetCollection(
                    ProgressKeys.PaidMoonsSurvived),
                StringComparer.OrdinalIgnoreCase);

            if (!survivedPaidMoons.Add(moon))
                return;

            AchievementProgressManager.SetValue(
                ProgressKeys.PaidMoonsSurvived,
                string.Join(",", survivedPaidMoons));

            AchievementProgressManager.SetCounter(
                ProgressKeys.PaidMoonsSurvivedCount,
                survivedPaidMoons.Count);

            if (survivedPaidMoons.IsSupersetOf(PaidMoons))
            {
                AchievementManager.Unlock(
                    "exploration_touriste_de_luxe");
            }

            LethalLegendsPlugin.Log.LogDebug(
                $"[EXPLORATION][WEATHER] " +
                $"Paid moons survived={survivedPaidMoons.Count}/5");
        }

        public static void ResetDay()
        {
            currentMoon = null;
            dayActive = false;
            isEclipsed = false;
            leftShip = false;
            diedDuringDay = false;
            survivedDay = false;
            dayEnded = false;
        }
    }
}