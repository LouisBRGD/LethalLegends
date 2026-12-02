using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class LegendaryDayTracker
    {
        private static bool dayActive;
        private static bool tookDamage;
        private static bool diedDuringDay;
        private static bool enteredFacility;
        private static bool eclipsedDay;
        private static bool usedInverseTeleporter;
        private static bool missionImpossibleMoon;
        private static bool returnedAlive;
        private static bool lastSurvivor;
        private static int dailyKills;
        private static int lastSurvivorKills;
        private static bool exitedFacility;
        private static bool usedWeapon;
        private static EnemyAI? dancedEnemy;
        private enum MainCharacterStep
        {
            None,
            Teleported,
            Danced,
            Escaped,
            PickedUpScrap,
            Honked
        }

        private static MainCharacterStep mainCharacterStep;
        public static bool NeedsDance =>
            dayActive &&
            !diedDuringDay &&
            mainCharacterStep == MainCharacterStep.Teleported &&
            !AchievementManager.IsUnlocked(
                "legendary_the_main_character");

        public static bool NeedsHorn =>
            dayActive &&
            !diedDuringDay &&
            mainCharacterStep == MainCharacterStep.PickedUpScrap &&
            !AchievementManager.IsUnlocked(
                "legendary_the_main_character");

        public static bool NeedsWeaponTracking =>
            dayActive &&
            !usedWeapon &&
            !tookDamage &&
            !diedDuringDay &&
            !AchievementManager.IsUnlocked(
            "legendary_ghost_protocol");

        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap ||
                !HasPendingAchievements())
                return;

            dayActive = true;

            eclipsedDay =
                level.currentWeather ==
                LevelWeatherType.Eclipsed;

            string moonName =
                MoonCatalog.Normalize(level.PlanetName);

            missionImpossibleMoon =
                string.Equals(
                    moonName,
                    "Titan",
                    System.StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    moonName,
                    "Artifice",
                    System.StringComparison.OrdinalIgnoreCase);
        }
        public static void RecordInverseTeleport()
        {
            if (!dayActive)
                return;

            usedInverseTeleporter = true;
            enteredFacility = true;

            if (!diedDuringDay &&
                mainCharacterStep == MainCharacterStep.None &&
                !AchievementManager.IsUnlocked(
                    "legendary_the_main_character"))
            {
                mainCharacterStep =
                    MainCharacterStep.Teleported;
            }
        }

        public static void RecordDamage()
        {
            if (!dayActive || tookDamage)
                return;

            tookDamage = true;

            LegendaryStreakTracker.InvalidateStreaks(
                invalidateChosenOne: true,
                invalidateImmortal: false);
        }

        public static void RecordDeath()
        {
            if (!dayActive || diedDuringDay)
                return;

            diedDuringDay = true;

            LegendaryStreakTracker.InvalidateStreaks(
                invalidateChosenOne: true,
                invalidateImmortal: true);
        }

        public static void RecordFacilityEntry()
        {
            if (dayActive)
                enteredFacility = true;
        }

        public static void CaptureDayResult()
        {
            if (!dayActive)
                return;

            var round = StartOfRound.Instance;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            returnedAlive =
                player != null &&
                player.isPlayerControlled &&
                !player.isPlayerDead &&
                player.isInHangarShipRoom &&
                !diedDuringDay;

            lastSurvivor =
                returnedAlive &&
                round != null &&
                round.connectedPlayersAmount > 0 &&
                round.livingPlayers == 1;

            dailyKills = KillTracker.DailyKills;

            lastSurvivorKills =
                KillTracker.LastSurvivorKills;
        }

        public static void CommitDay(int deliveredCount, long deliveredValue, bool survivedDay)
        {
            if (!dayActive)
                return;

            bool survived =
                survivedDay &&
                returnedAlive &&
                !diedDuringDay;

            LegendaryStreakTracker.RecordDay(
                survived &&
                !tookDamage &&
                deliveredCount > 0,

                survived &&
                enteredFacility &&
                deliveredCount > 0
            );

            if (survived)
            {
                CheckCombatAchievements(deliveredValue);
                CheckMissionAchievements(deliveredValue);
                CheckSequenceAchievements(deliveredValue);
            }

            ResetDay();
        }

        private static void CheckCombatAchievements(
            long deliveredValue)
        {
            // Faker
            if (!tookDamage &&
                dailyKills >= 10 &&
                !AchievementManager.IsUnlocked(
                    "legendary_faker"))
            {
                AchievementManager.Unlock(
                    "legendary_faker");
            }

            if (!lastSurvivor ||
                deliveredValue < 1000)
                return;

            // One Man Army
            if (lastSurvivorKills >= 5 &&
                !AchievementManager.IsUnlocked(
                    "legendary_one_man_army"))
            {
                AchievementManager.Unlock(
                    "legendary_one_man_army");
            }

            // Legend Never die
            if (eclipsedDay &&
                dailyKills >= 10 &&
                !AchievementManager.IsUnlocked(
                    "legendary_legend_never_die"))
            {
                AchievementManager.Unlock(
                    "legendary_legend_never_die");
            }
        }

        private static void CheckMissionAchievements(long deliveredValue)
        {
            if (!usedInverseTeleporter)
                return;

            // Against All Odds
            if (eclipsedDay &&
                deliveredValue >= 1000 &&
                !AchievementManager.IsUnlocked(
                    "legendary_against_all_odds"))
            {
                AchievementManager.Unlock(
                    "legendary_against_all_odds");
            }

            // Mission: Impossible
            if (missionImpossibleMoon &&
                !tookDamage &&
                deliveredValue >= 500 &&
                !AchievementManager.IsUnlocked(
                    "legendary_mission_impossible"))
            {
                AchievementManager.Unlock(
                    "legendary_mission_impossible");
            }
        }

        public static void ResetDay()
        {
            dayActive = false;
            tookDamage = false;
            diedDuringDay = false;
            enteredFacility = false;

            eclipsedDay = false;
            usedInverseTeleporter = false;
            missionImpossibleMoon = false;

            returnedAlive = false;
            lastSurvivor = false;

            dailyKills = 0;
            lastSurvivorKills = 0;

            exitedFacility = false;
            usedWeapon = false;

            dancedEnemy = null;
            mainCharacterStep = MainCharacterStep.None;
        }

        public static void RecordFacilityExit()
        {
            if (dayActive && enteredFacility)
                exitedFacility = true;
        }

        public static void RecordWeaponUse()
        {
            if (dayActive)
                usedWeapon = true;
        }

        public static void RecordDance(EnemyAI enemy)
        {
            if (!NeedsDance ||
                enemy == null ||
                enemy.isEnemyDead)
                return;

            dancedEnemy = enemy;

            mainCharacterStep =
                MainCharacterStep.Danced;
        }

        public static void RecordScrapPickup(
    GrabbableObject item)
        {
            if (!dayActive ||
                diedDuringDay ||
                mainCharacterStep != MainCharacterStep.Danced ||
                item == null ||
                !item.itemProperties.isScrap ||
                item.scrapPersistedThroughRounds ||
                item.isInShipRoom)
                return;

            if (dancedEnemy == null ||
                dancedEnemy.isEnemyDead)
            {
                dancedEnemy = null;

                mainCharacterStep =
                    MainCharacterStep.Teleported;

                return;
            }

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            if ((player.transform.position -
                dancedEnemy.transform.position).sqrMagnitude < 400f)
                return;

            mainCharacterStep =
                MainCharacterStep.Escaped;

            dancedEnemy = null;

            mainCharacterStep =
                MainCharacterStep.PickedUpScrap;
        }

        public static void RecordHorn()
        {
            if (!NeedsHorn)
                return;

            mainCharacterStep = MainCharacterStep.Honked;
        }

        private static void CheckSequenceAchievements(long deliveredValue)
        {
            // Ghost Protocol
            if (enteredFacility &&
                exitedFacility &&
                !tookDamage &&
                !usedWeapon &&
                deliveredValue >= 1000 &&
                !AchievementManager.IsUnlocked(
                    "legendary_ghost_protocol"))
            {
                AchievementManager.Unlock(
                    "legendary_ghost_protocol");
            }

            // The Main Character
            if (mainCharacterStep == MainCharacterStep.Honked &&
                !AchievementManager.IsUnlocked(
                    "legendary_the_main_character"))
            {
                AchievementManager.Unlock(
                    "legendary_the_main_character");
            }
        }

        private static bool HasPendingAchievements()
        {
            return
                !AchievementManager.IsUnlocked(
                    "legendary_the_chosen_one") ||
                !AchievementManager.IsUnlocked(
                    "legendary_the_immortal") ||
                !AchievementManager.IsUnlocked(
                    "legendary_faker") ||
                !AchievementManager.IsUnlocked(
                    "legendary_one_man_army") ||
                !AchievementManager.IsUnlocked(
                    "legendary_legend_never_die") ||
                !AchievementManager.IsUnlocked(
                    "legendary_against_all_odds") ||
                !AchievementManager.IsUnlocked(
                    "legendary_mission_impossible") ||
                !AchievementManager.IsUnlocked(
                    "legendary_ghost_protocol") ||
                !AchievementManager.IsUnlocked(
                    "legendary_the_main_character");
        }
    }
}