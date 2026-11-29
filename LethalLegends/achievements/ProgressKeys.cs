
namespace LethalLegends.Achievements
{
    public static class ProgressKeys
    {
        // ============================================================
        // DEATHS
        // ============================================================

        public const string TotalDeaths = "deaths.total";
        public const string DeathStreak = "deaths.streak";
        public const string LastDeathType = "deaths.last_type";

        public static string DeathsByType(string deathType)
        {
            return $"deaths.by_type.{deathType}";
        }

        // ============================================================
        // KILLS
        // ============================================================

        public const string TotalKills = "kills.total";
        public const string UniqueEnemiesKilled = "kills.unique_enemies";

        // ============================================================
        // EXPLORATION
        // ============================================================

        public const string TotalLandings = "exploration.total_landings";
        public const string UniqueMoonsVisited = "exploration.unique_moons";
        public const string UniqueMoonsVisitedCount = "exploration.unique_moons_count";
        public const string RunUniqueMoonsCount = "exploration.run_unique_moons_count";
        public const string RunFreeMoonsCount = "exploration.run_free_moons_count";
        public const string MoonsWithoutDeathCount = "exploration.moons_without_death_count";
        public const string EclipsedDaysSurvived = "exploration.eclipsed_days_survived";
        public const string PaidMoonsSurvived = "exploration.paid_moons_survived";
        public const string PaidMoonsSurvivedCount = "exploration.paid_moons_survived_count";
        public const string EclipsedDaysWithoutDeath = "exploration.eclipsed_days_without_death";
        public const string TotalFacilityEntries = "exploration.total_facility_entries";
        public const string TotalFireExitUses = "exploration.total_fire_exit_uses";
        public const string ScrapMoonsWithoutDeath = "exploration.scrap_moons_without_death";
        public const string RunScrapMoonsCount = "exploration.run_scrap_moons_count";
        public const string RunCompletedQuotas = "exploration.run_completed_quotas";

        public static string KillsByEnemy(string enemyId)
        {
            return $"kills.by_enemy.{enemyId}";
        }

        public static string KillsByWeapon(string weaponId)
        {
            return $"kills.by_weapon.{weaponId}";
        }

        // ============================================================
        // SCRAP
        // ============================================================

        public const string TotalScrapDelivered = "scrap.total_delivered";
        public const string TotalScrapValue = "scrap.total_value";
        public const string BestRoundScrapValue = "scrap.best_round_value";

        // ============================================================
        // SURVIVAL
        // ============================================================

        public const string TotalRoundsSurvived = "survival.rounds";
    }
}
