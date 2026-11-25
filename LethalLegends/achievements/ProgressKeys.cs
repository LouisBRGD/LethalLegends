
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
