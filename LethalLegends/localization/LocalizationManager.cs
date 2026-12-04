using BepInEx.Configuration;

namespace LethalLegends.Localization
{
    public static class LocalizationManager
    {
        private static ConfigEntry<string> language = null!;

        public static bool IsFrench => language.Value == "fr";

        public static void Initialize(ConfigFile config)
        {
            language = config.Bind(
                "General",
                "Language",
                "en",
                new ConfigDescription(
                    "Display language of Lethal Legends.",
                    new AcceptableValueList<string>("en", "fr")
                )
            );
            DeathTranslations.RegisterAll();
            KillTranslations.RegisterAll();
            ExplorationTranslations.RegisterAll();
            ScrapEconomyTranslations.RegisterAll();
            FunSecretsTranslations.RegisterAll();
            LegendaryTranslations.RegisterAll();

        }

        public static void SetLanguage(string value)
        {
            if (value != "en" && value != "fr")
                return;

            if (language.Value == value)
                return;

            language.Value = value;
        }

        public static string Translate(string french, string english)
        {
            return IsFrench ? french : english;
        }
    }
}