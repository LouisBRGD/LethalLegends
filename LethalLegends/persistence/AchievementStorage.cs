using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace LethalLegends.Persistence
{
    public static class AchievementStorage
    {
        private static ConfigEntry<string>? savedAchievements;

        public static void Initialize(ConfigFile config)
        {
            savedAchievements = config.Bind(
                "Achievements",
                "Unlocked",
                "",
                "Liste des succès débloqués par le joueur."
            );
        }

        public static HashSet<string> Load()
        {
            if (savedAchievements == null)
                throw new InvalidOperationException(
                    "AchievementStorage n'est pas initialisé."
                );

            return new HashSet<string>(
                savedAchievements.Value.Split(
                    new[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries
                )
            );
        }

        public static void Save(IEnumerable<string> achievementIds)
        {
            if (savedAchievements == null)
                throw new InvalidOperationException(
                    "AchievementStorage n'est pas initialisé."
                );

            savedAchievements.Value = string.Join(",", achievementIds);
        }
    }
}