
using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace LethalLegends.Persistence
{
    public static class AchievementStorage
    {
        private static ConfigFile? configFile;
        private static bool isDirty;
        private static ConfigEntry<string>? savedAchievements;

        // ============================================================
        // INITIALIZATION
        // ============================================================

        public static void Initialize(ConfigFile config)
        {
            configFile = config;
            configFile.SaveOnConfigSet = false;

            savedAchievements = config.Bind(
                "Achievements",
                "Unlocked",
                "",
                "Liste des succès débloqués par le joueur."
            );

            configFile.SettingChanged += (_, _) => SaveProgress();
            isDirty = true;
        }

        // ============================================================
        // UNLOCKED ACHIEVEMENTS
        // ============================================================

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

            SaveProgress();
        }

        // ============================================================
        // PERSISTENT PROGRESS
        // ============================================================

        public static ConfigEntry<T> BindProgress<T>(
            string key,
            T defaultValue)
        {
            if (configFile == null)
                throw new InvalidOperationException(
                    "AchievementStorage n'est pas initialisé."
                );

            return configFile.Bind(
                "Progress",
                key,
                defaultValue,
                $"Progression persistante : {key}"
            );
        }

        public static void SaveProgress()
        {
            isDirty = true;
        }

        public static void Flush()
        {
            if (configFile == null || !isDirty)
                return;

            try
            {
                configFile.Save();
                isDirty = false;
            }
            catch (Exception exception)
            {
                LethalLegendsPlugin.Log.LogError(
                    $"Failed to save achievement progress: {exception}");
            }
        }
    }
}
