using System.Collections.Generic;

namespace LethalLegends.Achievements.Catalog
{
    public static class ExplorationAchievements
    {
        public static IEnumerable<AchievementDefinition> GetAll()
        {
            // ====================================================
            // LANDINGS
            // ====================================================

            yield return Create(
                "exploration_astronaute",
                "Astronaute",
                "Atterrir 1 fois sur une lune.",
                AchievementRarity.Easy,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_voyageur_spatial",
                "Voyageur spatial",
                "Atterrir 10 fois sur une lune.",
                AchievementRarity.Medium,
                ProgressKeys.TotalLandings,
                10,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_neil_armstrong",
                "Neil Armstrong",
                "Atterrir 100 fois sur une lune.",
                AchievementRarity.Hard,
                ProgressKeys.TotalLandings,
                100,
                visibility: AchievementVisibility.Classic
            );

            // ====================================================
            // INDIVIDUAL MOONS
            // ====================================================

            yield return Create(
                "exploration_rat_de_laboratoire",
                "Rat de Laboratoire",
                "Atterrir sur Experimentation."
            );

            yield return Create(
                "exploration_assurance_tous_risques",
                "Assurance tous risques",
                "Atterrir sur Assurance."
            );

            yield return Create(
                "exploration_junggler",
                "Junggler",
                "Atterrir sur Vow."
            );

            yield return Create(
                "exploration_offense",
                "Offensé",
                "Atterrir sur Offense."
            );

            yield return Create(
                "exploration_martien",
                "Martien",
                "Atterrir sur March."
            );

            yield return Create(
                "exploration_intransigeant",
                "Intransigeant",
                "Atterrir sur Adamance."
            );

            yield return Create(
                "exploration_rends_l_argent",
                "Rends l'argent",
                "Atterrir sur Rend."
            );

            yield return Create(
                "exploration_amateur_de_manoirs",
                "Amateur de Manoirs",
                "Atterrir sur Dine."
            );

            yield return Create(
                "exploration_gout_de_luxe",
                "Goût de luxe",
                "Atterrir sur Titan."
            );

            yield return Create(
                "exploration_14_juillet",
                "14 juillet",
                "Atterrir sur Artifice."
            );

            yield return Create(
                "exploration_baby_boss",
                "Baby Boss",
                "Atterrir sur Embrion."
            );

            // ====================================================
            // MOON COLLECTION
            // ====================================================

            yield return Create(
                "exploration_globe_trotter",
                "Globe-Trotter",
                "Visiter toutes les lunes accessibles au cours de plusieurs parties.",
                AchievementRarity.Hard,
                ProgressKeys.UniqueMoonsVisitedCount,
                11
            );

            yield return Create(
                "exploration_premium",
                "Premium",
                "Visiter une lune payante.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_tour_du_monde",
                "Tour du monde",
                "Visiter 5 lunes différentes au cours d'une même partie.",
                AchievementRarity.Medium,
                ProgressKeys.RunUniqueMoonsCount,
                5,
                visibility: AchievementVisibility.Hint,
                hint: "Pourquoi rester au même endroit ?"
            );

            yield return Create(
                "exploration_sale_pauvre",
                "Sale pauvre",
                "Visiter toutes les lunes gratuites au cours d'une même partie.",
                AchievementRarity.Medium,
                ProgressKeys.RunFreeMoonsCount,
                6,
                visibility: AchievementVisibility.Hint,
                hint: "Voyager sans dépenser un centime."
            );

            yield return Create(
                "exploration_quota_parfait",
                "Quota Parfait",
                "Atterrir sur 3 lunes différentes sans mourir.",
                AchievementRarity.Medium,
                ProgressKeys.MoonsWithoutDeathCount,
                3,
                visibility: AchievementVisibility.Hint,
                hint: "Trois destinations sans y laisser ta peau."
            );

            yield return Create(
                "exploration_vers_l_infini",
                "Vers l'infini",
                "Visiter toutes les lunes accessibles au cours d'une même partie.",
                AchievementRarity.Hard,
                ProgressKeys.RunUniqueMoonsCount,
                11,
                visibility: AchievementVisibility.Hint,
                hint: "Aucun monde ne doit rester inexploré."
            );

            yield return Create(
                "exploration_the_mandalorian",
                "The Mandalorian",
                "Visiter 5 lunes différentes sans mourir.",
                AchievementRarity.Hard,
                ProgressKeys.MoonsWithoutDeathCount,
                5,
                visibility: AchievementVisibility.Hint,
                hint: "Le voyage est dangereux, telle est la voie."
            );

            yield return Create(
                "exploration_star_lord",
                "Star-Lord",
                "Visiter toutes les lunes accessibles au cours d'une même partie sans mourir.",
                AchievementRarity.Impossible,
                ProgressKeys.MoonsWithoutDeathCount,
                11,
                visibility: AchievementVisibility.Hint,
                hint: "Parcours la galaxie sans y laisser ta peau."
            );

            yield return Create(
                "exploration_impermeable",
                "Imperméable",
                "Visiter une lune par temps de pluie."
            );

            yield return Create(
                "exploration_la_tete_dans_les_nuages",
                "La tête dans les nuages",
                "Visiter une lune par temps de brouillard."
            );

            yield return Create(
                "exploration_pikachu",
                "Pikachu",
                "Visiter une lune par temps orageux."
            );

            yield return Create(
                "exploration_soleil_noir",
                "Soleil Noir",
                "Visiter une lune par temps d'éclipse.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_tsunami",
                "Tsunami",
                "Visiter une lune inondée.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_shadow_walker",
                "Shadow Walker",
                "Survivre à 3 journées sur des lunes éclipsées.",
                AchievementRarity.Hard,
                ProgressKeys.EclipsedDaysSurvived,
                3
            );

            yield return Create(
                "exploration_touriste_de_luxe",
                "Touriste de Luxe",
                "Revenir vivant de chaque lune payante au moins une fois.",
                AchievementRarity.Hard,
                ProgressKeys.PaidMoonsSurvivedCount,
                5
            );

            yield return Create(
                "exploration_fearless",
                "FearLess",
                "Survivre à une journée sur une lune éclipsée sans rester dans le vaisseau toute la journée.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_eclipse_lord",
                "Eclipse Lord",
                "Survivre à 5 journées éclipsées sans mourir entre ces journées au cours d'une même partie.",
                AchievementRarity.Impossible,
                ProgressKeys.EclipsedDaysWithoutDeath,
                5,
                visibility: AchievementVisibility.Hint,
                hint: "Fais des ténèbres ta seconde maison."
            );

            yield return Create(
                "exploration_visiteur",
                "Visiteur",
                "Entrer une fois dans une installation.",
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_explorateur_aguerri",
                "Explorateur Aguerri",
                "Entrer 50 fois dans une installation.",
                AchievementRarity.Medium,
                ProgressKeys.TotalFacilityEntries,
                50,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_company_enjoyer",
                "Company Enjoyer",
                "Entrer 500 fois dans une installation.",
                AchievementRarity.Hard,
                ProgressKeys.TotalFacilityEntries,
                500,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_prudent",
                "Prudent",
                "Utiliser une fois une sortie de secours.",
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_pompier",
                "Pompier",
                "Utiliser 25 fois une sortie de secours.",
                AchievementRarity.Medium,
                ProgressKeys.TotalFireExitUses,
                25,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_magicien",
                "Magicien",
                "Utiliser 100 fois une sortie de secours.",
                AchievementRarity.Hard,
                ProgressKeys.TotalFireExitUses,
                100,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "exploration_premier_jour",
                "1er jour",
                "Entrer dans une installation par l'entrée principale."
            );

            yield return Create(
                "exploration_habitue",
                "Habitué",
                "Entrer dans une installation par une sortie de secours."
            );

            yield return Create(
                "exploration_passe_partout",
                "Passe-partout",
                "Entrer et ressortir d'une installation par deux accès différents.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_par_derriere",
                "Par derrière",
                "Entrer par une sortie de secours et ressortir par l'entrée principale sans subir de dégâts.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_locataire",
                "Locataire",
                "Rester 5 minutes dans une installation et en ressortir vivant.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_airbnb",
                "AirBNB",
                "Rester 10 minutes dans une installation et en ressortir vivant.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_randonneur",
                "Randonneur",
                "Passer 10 minutes à l'extérieur du vaisseau et revenir vivant.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_mission_impossible",
                "Mission Impossible",
                "Regagner le vaisseau dans les dernières minutes avant son départ automatique.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_reperage",
                "Repérage",
                "Revenir au vaisseau après avoir exploré l'installation sans ramasser de scrap.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_naturiste",
                "Naturiste",
                "Atteindre une installation sans utiliser d'équipement.",
                AchievementRarity.Medium
            );

            yield return Create(
                "exploration_dardevil",
                "Dardevil",
                "Entrer dans une installation et en ressortir vivant sans utiliser de lampe torche.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_lara_croft",
                "Lara Croft",
                "Visiter 3 lunes différentes en rapportant au moins un scrap de chacune sans mourir.",
                AchievementRarity.Hard,
                ProgressKeys.ScrapMoonsWithoutDeath,
                3
            );

            yield return Create(
                "exploration_ackerman",
                "Ackerman",
                "Atterrir sur Titan et rentrer vivant avec au moins 500 crédits de scrap.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_rambo",
                "Rambo",
                "Atterrir sur Artifice et rentrer vivant avec au moins 500 crédits de scrap.",
                AchievementRarity.Hard
            );

            yield return Create(
                "exploration_galactic_collector",
                "Galactic Collector",
                "Rapporter au moins un scrap de chaque lune accessible au cours d'une même partie.",
                AchievementRarity.Impossible,
                ProgressKeys.RunScrapMoonsCount,
                11,
                visibility: AchievementVisibility.Hint,
                hint: "Un souvenir de chaque destination."
            );

            yield return Create(
                "exploration_the_goat",
                "The GOAT",
                "Survivre à 10 quotas consécutifs en visitant 10 lunes différentes.",
                AchievementRarity.Impossible,
                ProgressKeys.RunCompletedQuotas,
                10,
                visibility: AchievementVisibility.Hint,
                hint: "Une carrière exemplaire à travers la galaxie."
            );
        }

        private static AchievementDefinition Create(
            string id,
            string name,
            string description,
            AchievementRarity rarity = AchievementRarity.Easy,
            string progressKey = "",
            long progressTarget = 0,
            AchievementVisibility visibility = AchievementVisibility.Secret,
            string hint = "")
        {
            return new AchievementDefinition(
                id,
                name,
                description,
                name,
                visibility,
                hint,
                rarity,
                AchievementCategory.Exploration,
                progressKey: progressKey,
                progressTarget: progressTarget
            );
        }
    }
}