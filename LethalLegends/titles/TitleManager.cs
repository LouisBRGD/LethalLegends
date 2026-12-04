
using LethalLegends.Achievements;
using LethalLegends.Localization;
using BepInEx.Configuration;

namespace LethalLegends.Titles
{
    public static class TitleManager
    {
        private static ConfigEntry<string>? selectedTitle;
        private static readonly Dictionary<string, AchievementDefinition> TitlesByName = new();

        public static void Initialize(ConfigFile config)
        {
            selectedTitle = config.Bind(
                "Titles",
                "SelectedTitle",
                "",
                "Titre actuellement équipé par le joueur."
            );
        }

        public static string GetSelectedTitle()
        {
            return selectedTitle?.Value ?? "";
        }

        public static bool EquipTitle(string title)
        {
            if (selectedTitle == null)
                return false;

            // Vérifie que le titre est débloqué.
            bool unlocked = Achievements.AchievementManager.GetAll()
                .Any(achievement =>
                    achievement.Title == title &&
                    Achievements.AchievementManager.IsUnlocked(
                        achievement.Id
                    )
                );

            if (!unlocked)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"Impossible d'équiper le titre : {title}"
                );

                return false;
            }

            // Évite les envois réseau inutiles.
            if (selectedTitle.Value == title)
                return true;

            selectedTitle.Value = title;

            // Informe les autres joueurs du lobby.
            TitleNetworkSync.SendLocalTitle();

            return true;
        }

        public static void UnequipTitle()
        {
            if (selectedTitle == null)
                return;

            if (string.IsNullOrEmpty(selectedTitle.Value))
                return;

            selectedTitle.Value = "";

            // Informe les autres joueurs que le titre a été retiré.
            TitleNetworkSync.SendLocalTitle();
        }

        public static List<string> GetUnlockedTitles()
        {
            return Achievements.AchievementManager.GetAll()
                .Where(achievement =>
                    Achievements.AchievementManager.IsUnlocked(
                        achievement.Id
                    )
                )
                .Select(achievement => achievement.Title)
                .Distinct()
                .ToList();
        }

        private static void InitializeTitleCache()
        {
            foreach (var achievement in AchievementManager.GetAll())
            {
                if (!string.IsNullOrEmpty(achievement.Title))
                {
                    TitlesByName.TryAdd(
                        achievement.Title,
                        achievement
                    );
                }
            }
        }

        public static string GetLocalizedTitle(string title)
        {
            if (string.IsNullOrEmpty(title) ||
                LocalizationManager.IsFrench)
            {
                return title;
            }

            if (TitlesByName.Count == 0)
                InitializeTitleCache();

            return TitlesByName.TryGetValue(title, out var achievement)
                ? achievement.LocalizedTitle
                : title;
        }
    }
}
