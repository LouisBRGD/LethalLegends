using UnityEngine;
using LethalLegends.Achievements;
using LethalLegends.Localization;

namespace LethalLegends.UI
{
    public static class AchievementRarityUI
    {
        // ============================================================
        // RARITY COLORS
        // ============================================================

        public static Color GetColor(AchievementRarity rarity)
        {
            return rarity switch
            {
                AchievementRarity.Easy => Color.white,
                AchievementRarity.Medium => new Color32(87, 158, 255, 255),
                AchievementRarity.Hard => new Color32(255, 77, 77, 255),
                AchievementRarity.Impossible => new Color32(255, 198, 92, 255),
                AchievementRarity.Ultimate => Color.HSVToRGB(
                    Mathf.Repeat(Time.realtimeSinceStartup * 0.35f, 1f),
                    0.8f,
                    1f
                ),
                _ => Color.white
            };
        }

        // ============================================================
        // RARITY LABELS
        // ============================================================

        public static string GetLabel(AchievementRarity rarity)
        {
            return rarity switch
            {
                AchievementRarity.Easy =>
                    LocalizationManager.Translate("FACILE", "EASY"),

                AchievementRarity.Medium =>
                    LocalizationManager.Translate("MOYEN", "MEDIUM"),

                AchievementRarity.Hard =>
                    LocalizationManager.Translate("DIFFICILE", "HARD"),

                AchievementRarity.Impossible =>
                    LocalizationManager.Translate("IMPOSSIBLE", "IMPOSSIBLE"),

                AchievementRarity.Ultimate =>
                    LocalizationManager.Translate("LÉGENDAIRE", "LEGENDARY"),

                _ => rarity.ToString().ToUpperInvariant()
            };
        }
    }
}