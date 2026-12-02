using System.Collections.Generic;

namespace LethalLegends.Achievements.Catalog
{
    internal static class LegendaryAchievements
    {
        public static IEnumerable<AchievementDefinition> GetAll()
        {
            yield return Create(
                "legendary_the_chosen_one",
                "The Chosen One",
                "Terminer 5 journées consécutives sans mourir, sans subir de dégâts et en rapportant au moins un scrap chaque jour.",
                ProgressKeys.LegendaryChosenOneStreak,
                5
            );

            yield return Create(
                "legendary_one_man_army",
                "One Man Army",
                "Être le dernier survivant, tuer 5 monstres, récupérer au moins 1000 crédits de scrap et rentrer vivant au vaisseau durant la même journée."
            );

            yield return Create(
                "legendary_ghost_protocol",
                "Ghost Protocol",
                "Entrer dans une installation, récupérer au moins 1000 crédits de scrap et ressortir vivant sans subir de dégâts ni utiliser d'arme."
            );

            yield return Create(
                "legendary_against_all_odds",
                "Against All Odds",
                "Survivre à une journée sur une lune éclipsée après avoir utilisé le téléporteur inversé, puis revenir au vaisseau avec au moins 1000 crédits de scrap."
            );

            yield return Create(
                "legendary_the_main_character",
                "The Main Character",
                "Utiliser le téléporteur inversé, danser devant un monstre, lui échapper, ramasser un scrap, klaxonner depuis le vaisseau et repartir vivant, le tout dans une seule journée."
            );

            yield return Create(
                "legendary_the_perfect_run",
                "The Perfect Run",
                "Réussir 3 quotas consécutifs sans aucune mort dans l'équipe, uniquement sur Titan, Dine ou Rend.",
                ProgressKeys.LegendaryPerfectRunStreak,
                3
            );

            yield return Create(
                "legendary_faker",
                "Faker",
                "Tuer 10 monstres au cours d'une même journée sans subir de dégâts, puis rentrer vivant au vaisseau."
            );

            yield return Create(
                "legendary_mission_impossible",
                "Mission: Impossible",
                "Atterrir sur Titan ou Artifice, utiliser le téléporteur inversé, récupérer au moins 500 crédits de scrap et revenir vivant sans subir de dégâts."
            );

            yield return Create(
                "legendary_the_immortal",
                "The Immortal",
                "Survivre à 20 journées consécutives en entrant dans une installation et en rapportant au moins un scrap à chaque journée.",
                ProgressKeys.LegendaryImmortalStreak,
                20
            );

            yield return Create(
                "legendary_legend_never_die",
                "Legend Never die",
                "Être le seul survivant d'une journée sur une lune éclipsée, tuer au moins 10 monstres et ramener 1000 crédits de scrap au vaisseau."
            );
        }

        private static AchievementDefinition Create(
       string id,
       string name,
       string description,
       string progressKey = "",
       long progressTarget = 0)
        {
            return new AchievementDefinition(
                id,
                name,
                description,
                name,
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Ultimate,
                AchievementCategory.LegendaryChallenges,
                progressKey: progressKey,
                progressTarget: progressTarget
            );
        }
    }
}