
using System.Collections.Generic;
using LethalLegends.Persistence;
using LethalLegends.UI;
using LethalLegends.Achievements.Catalog;

namespace LethalLegends.Achievements
{
    public static class AchievementManager
    {
        private static readonly Dictionary<string, AchievementDefinition> Achievements = new();

        private static readonly HashSet<string> UnlockedAchievements = new();

        public static void Initialize()
        {
            RegisterTestAchievements();

            foreach (AchievementDefinition achievement in DeathAchievements.GetAll())
            {
                Register(achievement);
            }

            foreach (var achievement in KillAchievements.GetAll())
            {
                Register(achievement);
            }

            foreach (var achievement in ExplorationAchievements.GetAll())
            {
                Register(achievement);
            }

            foreach (var achievement in ScrapEconomyAchievements.GetAll())
            {
                Register(achievement);
            }
            foreach (var achievement in FunSecretsAchievements.GetAll())
            {
                Register(achievement);
            }
            foreach (var achievement in LegendaryAchievements.GetAll())
            {
                Register(achievement);
            }

            AchievementProgressManager.SetCounter(
                ProgressKeys.UniqueMoonsVisitedCount,
                AchievementProgressManager.GetCollectionCount(
                    ProgressKeys.UniqueMoonsVisited
                )
            );
            AchievementProgressManager.SetCounter(
                ProgressKeys.PaidMoonsSurvivedCount,
                AchievementProgressManager.GetCollectionCount(
                    ProgressKeys.PaidMoonsSurvived
                )
            );

            UnlockedAchievements.Clear();

            foreach (string achievementId in AchievementStorage.Load())
            {
                if (Achievements.ContainsKey(achievementId))
                {
                    UnlockedAchievements.Add(achievementId);
                }
            }

            LethalLegendsPlugin.Log.LogInfo(
                $"{Achievements.Count} succès enregistrés."
            );

            LethalLegendsPlugin.Log.LogInfo(
                $"{UnlockedAchievements.Count} succès chargés depuis la sauvegarde."
            );
        }

        private static void Register(AchievementDefinition achievement)
        {
            if (Achievements.ContainsKey(achievement.Id))
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"Succès déjà enregistré : {achievement.Id}"
                );
                return;
            }

            Achievements.Add(achievement.Id, achievement);
        }

        private static void RegisterTestAchievements()
        {
            Register(new AchievementDefinition(
                "first_death",
                "Bienvenue dans la Compagnie",
                "Mourir pour la première fois.",
                "Chair à canon",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Deaths
            ));

            Register(new AchievementDefinition(
                "first_steps",
                "Premier pas",
                "Marcher quelques secondes.",
                "Promeneur du dimanche",
                AchievementVisibility.Hint,
                "Il faut bien commencer quelque part...",
                AchievementRarity.Impossible,
                AchievementCategory.Exploration
            ));

            Register(new AchievementDefinition(
                "curious",
                "Curieux, toi !",
                "Ouvrir le menu des succès.",
                "Petit curieux",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Ultimate,
                AchievementCategory.FunSecrets
            ));
        }

        public static bool Unlock(string achievementId)
        {
            if (!Achievements.TryGetValue(achievementId, out var achievement))
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"Succès inconnu : {achievementId}"
                );
                return false;
            }

            if (!UnlockedAchievements.Add(achievementId))
                return false;

            AchievementStorage.Save(UnlockedAchievements);

            LethalLegendsPlugin.Log.LogInfo(
                $"Succès débloqué : {achievement.Name} | Titre : {achievement.Title}"
            );

            AchievementNotification.Show(achievement);

            return true;
        }

        public static bool IsUnlocked(string achievementId)
        {
            return UnlockedAchievements.Contains(achievementId);
        }

        public static IEnumerable<AchievementDefinition> GetAll()
        {
            return Achievements.Values;
        }
    }
}
