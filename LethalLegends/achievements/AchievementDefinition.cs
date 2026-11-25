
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

        // Rarete du succes et couleur du titre
        public AchievementRarity Rarity { get; }

        // Categorie du succes
        public AchievementCategory Category { get; }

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
                AchievementCategory.FunSecrets)
        {
            Id = id;
            Name = name;
            Description = description;
            Title = title;
            Visibility = visibility;
            Hint = hint;
            Rarity = rarity;
            Category = category;
        }
    }
}
