using LethalLegends.Localization;

namespace LethalLegends.Achievements
{
    public class AchievementDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public string Title { get; }

        public AchievementVisibility Visibility { get; }
        public string Hint { get; }

        public AchievementRarity Rarity { get; }
        public AchievementCategory Category { get; }

        public string LocalizedName =>
            AchievementTranslations.GetName(Id, Name);

        public string LocalizedDescription =>
            AchievementTranslations.GetDescription(Id, Description);

        public string LocalizedHint =>
            AchievementTranslations.GetHint(Id, Hint);

        public string LocalizedTitle =>
            AchievementTranslations.GetTitle(Id, Title);

        // ============================================================
        // ACHIEVEMENT PROGRESSION
        // ============================================================

        public string ProgressKey { get; }
        public long ProgressTarget { get; }

        public bool HasVisibleProgress =>
            Visibility == AchievementVisibility.Classic &&
            !string.IsNullOrWhiteSpace(ProgressKey) &&
            ProgressTarget > 1;

        public AchievementDefinition(
            string id,
            string name,
            string description,
            string title,
            AchievementVisibility visibility =
                AchievementVisibility.Classic,
            string hint = "",
            AchievementRarity rarity =
                AchievementRarity.Easy,
            AchievementCategory category =
                AchievementCategory.FunSecrets,
            string progressKey = "",
            long progressTarget = 0)
        {
            Id = id;
            Name = name;
            Description = description;
            Title = title;
            Visibility = visibility;
            Hint = hint;
            Rarity = rarity;
            Category = category;

            ProgressKey = progressKey;
            ProgressTarget = progressTarget;
        }
    }
}