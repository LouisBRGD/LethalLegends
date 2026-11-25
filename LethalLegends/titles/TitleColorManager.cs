
using UnityEngine;
using LethalLegends.Achievements;

namespace LethalLegends.Titles
{
    public static class TitleColorManager
    {
        public static Color GetColor(AchievementRarity rarity)
        {
            switch (rarity)
            {
                case AchievementRarity.Easy:
                    return Color.white;

                case AchievementRarity.Medium:
                    return Hex("#00FF55");

                case AchievementRarity.Hard:
                    return Hex("#0080FF");

                case AchievementRarity.Impossible:
                    return Hex("#9900FF");

                case AchievementRarity.Legendary:
                    return Hex("#FFB800");

                case AchievementRarity.Extreme:
                    return Color.red;

                case AchievementRarity.Ultimate:
                    return GetRainbowColor();

                default:
                    return Color.white;
            }
        }

        // Arc-en-ciel anime pour les titres ultimes
        private static Color GetRainbowColor()
        {
            float hue = Mathf.Repeat(
                Time.unscaledTime * 0.15f,
                1f
            );

            return Color.HSVToRGB(hue, 1f, 1f);
        }

        // Pulsation lumineuse pour les titres ultimes
        public static Color GetUltimateGlowColor()
        {
            Color rainbow = GetRainbowColor();

            float intensity = Mathf.Lerp(
                0.7f,
                1f,
                (Mathf.Sin(Time.unscaledTime * 3f) + 1f) / 2f
            );

            return rainbow * intensity;
        }

        private static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(
                hex,
                out Color color))
            {
                return color;
            }

            return Color.white;
        }
    }
}
