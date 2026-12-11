
using System.IO;
using BepInEx.Configuration;

namespace LethalLegends.Persistence
{
    public static class AchievementStorage
    {
        private static ConfigFile? configFile;
        private static bool isDirty;
        private static ConfigEntry<string>? savedAchievements;
        private static ConfigEntry<bool>? resetPending;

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
            resetPending = config.Bind(
                "Achievements",
                "ResetPending",
                false,
                "Indique si une réinitialisation de la progression est demandée."
            );

            try
            {
                ApplyPendingReset();
            }
            catch (Exception exception)
            {
                LethalLegendsPlugin.Log.LogError(
                    $"Failed to reset achievement progress: {exception}"
                );
            }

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

        // ============================================================
        // PROGRESSION RESET
        // ============================================================

        public static void ResetUnlockedAchievements()
        {
            if (savedAchievements == null)
                throw new InvalidOperationException(
                    "AchievementStorage n'est pas initialisé."
                );

            savedAchievements.Value = string.Empty;

            SaveProgress();
        }

        public static bool IsResetPending()
        {
            return resetPending?.Value == true;
        }

        public static void RequestReset()
        {
            if (resetPending == null)
                throw new InvalidOperationException(
                    "AchievementStorage n'est pas initialisé."
                );

            resetPending.Value = true;

            SaveProgress();
            Flush();
        }

        private static void ApplyPendingReset()
        {
            if (configFile == null || !IsResetPending())
                return;

            string path = configFile.ConfigFilePath;

            // Sauvegarde de sécurité avant la réinitialisation.
            configFile.Save();
            File.Copy(path, path + ".reset.bak", true);

            var lines = File.ReadAllLines(path);
            var remainingLines = new List<string>();

            bool inProgressSection = false;

            foreach (string line in lines)
            {
                string trimmed = line.Trim();

                if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                {
                    inProgressSection = trimmed == "[Progress]";
                }

                if (!inProgressSection)
                    remainingLines.Add(line);
            }

            File.WriteAllLines(path, remainingLines.ToArray());

            configFile.Reload();

            ResetUnlockedAchievements();

            configFile.Bind("Titles", "SelectedTitle", "").Value = "";

            resetPending!.Value = false;

            SaveProgress();
            Flush();

            LethalLegendsPlugin.Log.LogInfo(
                "Achievement progression reset successfully."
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
