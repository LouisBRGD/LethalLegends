using System.Collections.Generic;

namespace LethalLegends.Achievements.Catalog
{
    public static class FunSecretsAchievements
    {
        public static IEnumerable<AchievementDefinition> GetAll()
        {
            // ====================================================
            // NORMAL TELEPORTER
            // ====================================================

            yield return Create(
                "fun_ou_suis_je",
                "Où suis-je ?",
                "Être téléporté 1 fois avec un téléporteur classique.",
                AchievementRarity.Easy,
                ProgressKeys.TotalNormalTeleports,
                1,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_son_goku",
                "Son Goku",
                "Être téléporté 10 fois avec un téléporteur classique.",
                AchievementRarity.Medium,
                ProgressKeys.TotalNormalTeleports,
                10,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_ultra_instinct",
                "Ultra Instinct",
                "Être téléporté 100 fois avec un téléporteur classique.",
                AchievementRarity.Hard,
                ProgressKeys.TotalNormalTeleports,
                100,
                visibility: AchievementVisibility.Classic
            );

            // ====================================================
            // INVERSE TELEPORTER
            // ====================================================

            yield return Create(
                "fun_terres_inconnues",
                "Terres inconnues",
                "Être téléporté 1 fois avec un téléporteur inversé.",
                AchievementRarity.Easy,
                ProgressKeys.TotalInverseTeleports,
                1,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_speedrunner",
                "SpeedRunner",
                "Être téléporté 10 fois avec un téléporteur inversé.",
                AchievementRarity.Medium,
                ProgressKeys.TotalInverseTeleports,
                10,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_fou_du_bus",
                "Fou du bus",
                "Être téléporté 50 fois avec un téléporteur inversé.",
                AchievementRarity.Hard,
                ProgressKeys.TotalInverseTeleports,
                50,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_mauvais_timing",
                "Mauvais Timing",
                "Être téléporté vers le vaisseau en transportant du scrap.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_scientifique_fou",
                "Scientifique fou",
                "Ramener un coéquipier vivant avec le téléporteur.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_too_late",
                "Too late",
                "Ramener le cadavre d'un coéquipier avec le téléporteur.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_ange_de_la_mort",
                "Ange de la mort",
                "Téléporter un coéquipier ayant moins de 20 PV alors qu'un monstre se trouve à moins de 5 mètres de lui.",
                AchievementRarity.Hard,
                visibility: AchievementVisibility.Hint,
                hint: "Une seconde de plus et il était trop tard."
            );

            yield return Create(
                "fun_chad",
                "Chad",
                "Survivre à une journée après avoir utilisé un téléporteur inversé.",
                AchievementRarity.Hard
            );

            yield return Create(
                "fun_roulette_russe",
                "Roulette Russe",
                "Faire revenir toute l'équipe vivante après une téléportation inversée de chaque joueur le même jour.",
                AchievementRarity.Impossible,
                visibility: AchievementVisibility.Hint,
                hint: "Tout le monde tente sa chance. Tout le monde revient."
            );

            yield return Create(
                "fun_roi_demon_immortel",
                "Roi-démon Immortel",
                "Survivre à 10 journées consécutives en utilisant un téléporteur inversé chaque jour.",
                AchievementRarity.Impossible,
                ProgressKeys.InverseTeleportSurvivalStreak,
                10,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_serveur",
                "Serveur",
                "Faire sonner la cloche de la Compagnie 1 fois.",
                AchievementRarity.Easy,
                ProgressKeys.TotalCompanyBellRings,
                1,
                            visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_ding_dong",
                "Ding Dong",
                "Faire sonner la cloche de la Compagnie 10 fois.",
                AchievementRarity.Medium,
                ProgressKeys.TotalCompanyBellRings,
                10,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_harceleur",
                "Harceleur",
                "Faire sonner la cloche de la Compagnie 100 fois.",
                AchievementRarity.Hard,
                ProgressKeys.TotalCompanyBellRings,
                100,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_driiiiiiing",
                "Driiiiiiing",
                "Faire sonner la cloche de la Compagnie 10 fois lors d'une même visite.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_petit_filou",
                "Petit filou",
                "Provoquer une attaque de la Compagnie en faisant sonner sa cloche et survivre.",
                AchievementRarity.Hard
            );

            yield return Create(
                "fun_pouet_pouet",
                "Pouet Pouet",
                "Utiliser un objet sonore 1 fois.",
                AchievementRarity.Easy,
                ProgressKeys.TotalNoiseMakerUses,
                1,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_signalisation",
                "Signalisation",
                "Utiliser un objet sonore 25 fois.",
                AchievementRarity.Medium,
                ProgressKeys.TotalNoiseMakerUses,
                25,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_insupportable",
                "Insupportable",
                "Utiliser un objet sonore 100 fois.",
                AchievementRarity.Hard,
                ProgressKeys.TotalNoiseMakerUses,
                100,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "fun_just_dance",
                "Just Dance",
                "Faire fonctionner un boombox.",
                AchievementRarity.Easy
            );

            yield return Create(
                "fun_spotify",
                "Spotify",
                "Faire jouer un boombox pendant 5 minutes sans interruption.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_par_ici",
                "Par ici",
                "Attirer un Eyeless Dog avec un objet sonore.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_malpoli",
                "Malpoli",
                "Pointer du doigt un coéquipier à moins de 5 mètres.",
                AchievementRarity.Easy
            );

            yield return Create(
                "fun_emote_diff",
                "Emote diff",
                "Danser à proximité d'un monstre et terminer la journée en vie.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_taunter_professionnel",
                "Taunter professionnel",
                "Danser à proximité de 3 espèces de monstres différentes durant une même journée et revenir vivant au vaisseau.",
                AchievementRarity.Hard,
                visibility: AchievementVisibility.Hint,
                hint: "Tous les monstres n'apprécient pas la même danse."
            );

            yield return Create(
                "fun_assassins_creed",
                "Assassin's creed",
                "Rester à moins de 5 mètres d'un même monstre pendant 30 secondes sans l'attaquer et revenir vivant.",
                AchievementRarity.Hard,
                visibility: AchievementVisibility.Hint,
                hint: "Reste proche de ta cible sans sortir ton arme."
            );

            yield return Create(
                "fun_tut_tut_fdp",
                "TUT TUT FDP",
                "Klaxonner depuis le vaisseau.",
                AchievementRarity.Easy
            );

            yield return Create(
                "fun_versailles",
                "C'est pas Versailles ici",
                "Allumer et éteindre sa lampe 10 fois en 10 secondes.",
                AchievementRarity.Easy,
                visibility: AchievementVisibility.Hint,
                hint: "Arrête de jouer avec la lumière !"
            );

            yield return Create(
                "fun_selection_naturelle",
                "Sélection naturelle",
                "Maintenir un masque devant son visage pendant 3 secondes sans se transformer.",
                AchievementRarity.Easy,
                visibility: AchievementVisibility.Hint,
                hint: "Résiste à la tentation de porter un autre visage."
            );

            yield return Create(
                "fun_missclick",
                "Missclick",
                "Ramasser un objet puis le lâcher moins d'une seconde après.",
                AchievementRarity.Easy
            );

            yield return Create(
                "fun_les_fleches",
                "Les flèches les flèches",
                "Dessiner sur une surface avec un spray de peinture.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_action_man",
                "Action man",
                "Utiliser un talkie-walkie pour communiquer avec un coéquipier situé à plus de 30 mètres.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_architecte",
                "Architecte",
                "Déployer une échelle extensible.",
                AchievementRarity.Medium
            );

            yield return Create(
                "fun_ingenieur_autrement",
                "Ingénieur Autrement",
                "Déployer 3 échelles extensibles différentes durant une même journée.",
                AchievementRarity.Hard,
                visibility: AchievementVisibility.Hint,
                hint: "Pourquoi se contenter d'une seule échelle ?"
            );

            yield return Create(
                "fun_forces_speciales",
                "Forces spéciales",
                "Utiliser 5 équipements différents durant une même journée et revenir vivant au vaisseau.",
                AchievementRarity.Hard,
                visibility: AchievementVisibility.Hint,
                hint: "Un bon soldat sait utiliser tout son équipement."
            );

            yield return Create(
                "fun_gign",
                "GIGN",
                "Faire revenir toute l'équipe vivante après une journée où chaque joueur a utilisé 5 équipements différents.",
                AchievementRarity.Impossible,
                visibility: AchievementVisibility.Hint,
                hint: "Une équipe polyvalente est une équipe qui survit."
            );

            yield return Create(
                "fun_boite_de_nuit",
                "Boîte de nuit",
                "Faire danser toute l'équipe simultanément dans le vaisseau.",
                AchievementRarity.Hard
            );

            yield return Create(
                "fun_danse_de_la_mort",
                "Danse de la mort",
                "Faire danser toute l'équipe simultanément à l'extérieur durant une éclipse et revenir tous vivants au vaisseau.",
                AchievementRarity.Impossible,
                visibility: AchievementVisibility.Hint,
                hint: "Quand le soleil disparaît, que la fête commence."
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
                AchievementCategory.FunSecrets,
                progressKey: progressKey,
                progressTarget: progressTarget
            );
        }
    }
}