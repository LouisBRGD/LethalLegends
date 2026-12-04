using System.Collections.Generic;

namespace LethalLegends.Localization
{
    public static class AchievementTranslations
    {
        private static readonly Dictionary<string, Translation>
            English = new();

        private sealed class Translation
        {
            public string Name { get; }
            public string Description { get; }
            public string Hint { get; }
            public string Title { get; }

            public Translation(
                string name,
                string description,
                string hint,
                string title)
            {
                Name = name;
                Description = description;
                Hint = hint;
                Title = title;
            }
        }

        public static void Register(
            string id,
            string name,
            string description,
            string hint = "",
            string? title = null)
        {
            English[id] = new Translation(
                name,
                description,
                hint,
                title ?? name);
        }

        public static string GetName(string id, string fallback)
        {
            return !LocalizationManager.IsFrench &&
                English.TryGetValue(id, out var translation)
                    ? translation.Name
                    : fallback;
        }

        public static string GetDescription(string id, string fallback)
        {
            return !LocalizationManager.IsFrench &&
                English.TryGetValue(id, out var translation)
                    ? translation.Description
                    : fallback;
        }

        public static string GetHint(string id, string fallback)
        {
            return !LocalizationManager.IsFrench &&
                English.TryGetValue(id, out var translation)
                    ? translation.Hint
                    : fallback;
        }

        public static string GetTitle(string id, string fallback)
        {
            return !LocalizationManager.IsFrench &&
                English.TryGetValue(id, out var translation)
                    ? translation.Title
                    : fallback;
        }
    }
}