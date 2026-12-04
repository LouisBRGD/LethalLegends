using System.Collections.Generic;

namespace LethalLegends.Achievements.Catalog
{
    public static class KillAchievements
    {
        public static IEnumerable<AchievementDefinition> GetAll()
        {
            // ============================================================
            // HOARDING BUG
            // Achievements: Voleur volé / Braqueur de banque / YIPEE
            // ============================================================

            yield return new AchievementDefinition(
                "kill_voleur_vole",
                "Voleur volé",
                "Tuer 1 Hoarding Bug.",
                "Voleur volé",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_braqueur_de_banque",
                "Braqueur de banque",
                "Tuer 10 Hoarding Bugs.",
                "Braqueur de banque",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("HoarderBugAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_yipee",
                "YIPEE",
                "Tuer 100 Hoarding Bugs.",
                "YIPEE",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("HoarderBugAI"),
                progressTarget: 100
            );

            // ============================================================
            // BRACKEN
            // Achievements: Chasseur de l'ombre / Briseur de nuques /
            // I am The danger
            // ============================================================

            yield return new AchievementDefinition(
                "kill_chasseur_de_l_ombre",
                "Chasseur de l'ombre",
                "Tuer 1 Bracken.",
                "Chasseur de l'ombre",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_briseur_de_nuques",
                "Briseur de nuques",
                "Tuer 5 Brackens.",
                "Briseur de nuques",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("FlowermanAI"),
                progressTarget: 5
            );

            yield return new AchievementDefinition(
                "kill_i_am_the_danger",
                "I am The danger",
                "Tuer 50 Brackens.",
                "I am The danger",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("FlowermanAI"),
                progressTarget: 50
            );

            // ============================================================
            // BUNKER SPIDER
            // Achievements: Ennemi des petites bêtes / Arachnicide /
            // Empereur d'Aragog
            // ============================================================

            yield return new AchievementDefinition(
                "kill_ennemi_des_petites_betes",
                "Ennemi des petites bêtes",
                "Tuer 1 Bunker Spider.",
                "Ennemi des petites bêtes",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_arachnicide",
                "Arachnicide",
                "Tuer 10 Bunker Spiders.",
                "Arachnicide",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("SandSpiderAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_empereur_d_aragog",
                "Empereur d'Aragog",
                "Tuer 100 Bunker Spiders.",
                "Empereur d'Aragog",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("SandSpiderAI"),
                progressTarget: 100
            );

            // ============================================================
            // BUTLER
            // Achievements: Licenciement abusif /
            // Bourreau des domestiques / Seigneur des RSAIstes
            // ============================================================

            yield return new AchievementDefinition(
                "kill_licenciement_abusif",
                "Licenciement abusif",
                "Tuer 1 Butler.",
                "Licenciement abusif",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_bourreau_des_domestiques",
                "Bourreau des domestiques",
                "Tuer 5 Butlers.",
                "Bourreau des domestiques",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("ButlerEnemyAI"),
                progressTarget: 5
            );

            yield return new AchievementDefinition(
                "kill_seigneur_des_rsaistes",
                "Seigneur des RSAIstes",
                "Tuer 50 Butlers.",
                "Seigneur des RSAIstes",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("ButlerEnemyAI"),
                progressTarget: 50
            );

            // ============================================================
            // MASKED
            // Achievements: Meurtrier / Tueur en série / Dexter
            // ============================================================

            yield return new AchievementDefinition(
                "kill_meurtrier",
                "Meurtrier",
                "Tuer 1 Masked.",
                "Meurtrier",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_tueur_en_serie",
                "Tueur en série",
                "Tuer 10 Masked.",
                "Tueur en série",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("MaskedPlayerEnemy"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_dexter",
                "Dexter",
                "Tuer 100 Masked.",
                "Dexter",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("MaskedPlayerEnemy"),
                progressTarget: 100
            );

            // ============================================================
            // NUTCRACKER
            // Achievements: Première danse / La valse des flocons /
            // Tchaïkovski
            // ============================================================

            yield return new AchievementDefinition(
                "kill_premiere_danse",
                "Première danse",
                "Tuer 1 Nutcracker.",
                "Première danse",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_la_valse_des_flocons",
                "La valse des flocons",
                "Tuer 10 Nutcrackers.",
                "La valse des flocons",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("NutcrackerEnemyAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_tchaikovski",
                "Tchaïkovski",
                "Tuer 100 Nutcrackers.",
                "Tchaïkovski",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("NutcrackerEnemyAI"),
                progressTarget: 100
            );

            // ============================================================
            // SNARE FLEA
            // Achievements: Epouilleur / Anti-parasitaire /
            // Sa majesté des mouches
            // ============================================================

            yield return new AchievementDefinition(
                "kill_epouilleur",
                "Epouilleur",
                "Tuer 1 Snare Flea.",
                "Epouilleur",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_anti_parasitaire",
                "Anti-parasitaire",
                "Tuer 10 Snare Fleas.",
                "Anti-parasitaire",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("CentipedeAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_sa_majeste_des_mouches",
                "Sa majesté des mouches",
                "Tuer 100 Snare Fleas.",
                "Sa majesté des mouches",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("CentipedeAI"),
                progressTarget: 100
            );

            // ============================================================
            // THUMPER
            // Achievements: Croche-patte / Briseur de jambes / Usain Bolt
            // ============================================================

            yield return new AchievementDefinition(
                "kill_croche_patte",
                "Croche-patte",
                "Tuer 1 Thumper.",
                "Croche-patte",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_briseur_de_jambes",
                "Briseur de jambes",
                "Tuer 10 Thumpers.",
                "Briseur de jambes",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("CrawlerAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_usain_bolt",
                "Usain Bolt",
                "Tuer 100 Thumpers.",
                "Usain Bolt",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("CrawlerAI"),
                progressTarget: 100
            );

            // ============================================================
            // BABOON HAWK
            // Achievements: Ornithologue / Chasseur de piafs /
            // Alfred Hitchcock
            // ============================================================

            yield return new AchievementDefinition(
                "kill_ornithologue",
                "Ornithologue",
                "Tuer 1 Baboon Hawk.",
                "Ornithologue",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_chasseur_de_piafs",
                "Chasseur de piafs",
                "Tuer 10 Baboon Hawks.",
                "Chasseur de piafs",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("BaboonBirdAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_alfred_hitchcock",
                "Alfred Hitchcock",
                "Tuer 100 Baboon Hawks.",
                "Alfred Hitchcock",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("BaboonBirdAI"),
                progressTarget: 100
            );

            // ============================================================
            // EYELESS DOG
            // Achievements: Silencieux / Dresseur de chiens /
            // La mort silencieuse
            // ============================================================

            yield return new AchievementDefinition(
                "kill_silencieux",
                "Silencieux",
                "Tuer 1 Eyeless Dog.",
                "Silencieux",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_dresseur_de_chiens",
                "Dresseur de chiens",
                "Tuer 5 Eyeless Dogs.",
                "Dresseur de chiens",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("MouthDogAI"),
                progressTarget: 5
            );

            yield return new AchievementDefinition(
                "kill_la_mort_silencieuse",
                "La mort silencieuse",
                "Tuer 25 Eyeless Dogs.",
                "La mort silencieuse",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("MouthDogAI"),
                progressTarget: 25
            );
            // ============================================================
            // FEIOPAR
            // Achievements: ChatCripant / Potit chat / UwUCat
            // ============================================================

            yield return new AchievementDefinition(
                "kill_chatcripant",
                "ChatCripant",
                "Tuer 1 Feiopar.",
                "ChatCripant",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_potit_chat",
                "Potit chat",
                "Tuer 5 Feiopars.",
                "Potit chat",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("PumaAI"),
                progressTarget: 5
            );

            yield return new AchievementDefinition(
                "kill_uwucat",
                "UwUCat",
                "Tuer 25 Feiopars.",
                "UwUCat",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("PumaAI"),
                progressTarget: 25
            );

            // ============================================================
            // FOREST KEEPER
            // Achievements: Bûcheron / Déforestation / Pyromane
            // ============================================================

            yield return new AchievementDefinition(
                "kill_bucheron",
                "Bûcheron",
                "Tuer 1 Forest Keeper.",
                "Bûcheron",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_deforestation",
                "Déforestation",
                "Tuer 5 Forest Keepers.",
                "Déforestation",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("ForestGiantAI"),
                progressTarget: 5
            );

            yield return new AchievementDefinition(
                "kill_pyromane",
                "Pyromane",
                "Tuer 10 Forest Keepers.",
                "Pyromane",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("ForestGiantAI"),
                progressTarget: 10
            );

            // ============================================================
            // GIANT SAPSUCKER
            // Achievement: Tueur Professionnel
            // ============================================================

            yield return new AchievementDefinition(
                "kill_tueur_professionnel",
                "Tueur Professionnel",
                "Tuer 1 Giant Sapsucker.",
                "Tueur Professionnel",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            // ============================================================
            // KIDNAPPER FOX
            // Achievements: Dora l'exploratrice / Chasseur de renards /
            // Feunard
            // ============================================================

            yield return new AchievementDefinition(
                "kill_dora_l_exploratrice",
                "Dora l'exploratrice",
                "Tuer 1 Kidnapper Fox.",
                "Dora l'exploratrice",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_chasseur_de_renards",
                "Chasseur de renards",
                "Tuer 5 Kidnapper Foxes.",
                "Chasseur de renards",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("BushWolfEnemy"),
                progressTarget: 5
            );

            yield return new AchievementDefinition(
                "kill_feunard",
                "Feunard",
                "Tuer 10 Kidnapper Foxes.",
                "Feunard",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("BushWolfEnemy"),
                progressTarget: 10
            );

            // ============================================================
            // MANTICOIL
            // Achievements: Chasseur de pigeons / Terreur du ciel /
            // Angry bird
            // ============================================================

            yield return new AchievementDefinition(
                "kill_chasseur_de_pigeons",
                "Chasseur de pigeons",
                "Tuer 1 Manticoil.",
                "Chasseur de pigeons",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_terreur_du_ciel",
                "Terreur du ciel",
                "Tuer 10 Manticoils.",
                "Terreur du ciel",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("DoublewingAI"),
                progressTarget: 10
            );

            yield return new AchievementDefinition(
                "kill_angry_bird",
                "Angry bird",
                "Tuer 100 Manticoils.",
                "Angry bird",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByEnemy("DoublewingAI"),
                progressTarget: 100
            );

            // ============================================================
            // WEAPON KILLS
            // ============================================================

            yield return new AchievementDefinition(
                "kill_bonk",
                "Bonk",
                "Tuer un monstre à la pelle.",
                "Bonk",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_agent_de_circulation",
                "Agent de circulation",
                "Tuer un monstre avec un panneau stop.",
                "Agent de circulation",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_psycho",
                "Psycho",
                "Tuer un monstre avec un couteau.",
                "Psycho",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_contre_uno",
                "Contr-uno",
                "Tuer un Nutcracker avec un fusil.",
                "Contr-uno",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_joyeuses_paques",
                "Joyeuses Pâques",
                "Tuer un monstre avec un œuf de Pâques.",
                "Joyeuses Pâques",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_sniper",
                "Sniper",
                "Tuer 100 monstres au fusil.",
                "Sniper",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills,
                progressKey: ProgressKeys.KillsByWeapon("shotgun"),
                progressTarget: 100
            );

            yield return new AchievementDefinition(
                "kill_terrain_mine",
                "Terrain miné",
                "Tuer un monstre avec une mine terrestre.",
                "Terrain miné",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            // ============================================================
            // CONTEXTUAL KILLS
            // ============================================================

            yield return new AchievementDefinition(
                "kill_triple_kill",
                "TripleKill",
                "Tuer 3 monstres en une journée.",
                "TripleKill",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_penta_kill",
                "PentaKill",
                "Tuer 5 monstres en une journée.",
                "PentaKill",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_nettoyeur",
                "Nettoyeur",
                "Tuer 2 monstres en 10 secondes.",
                "Nettoyeur",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_sanguinaire",
                "Sanguinaire",
                "Tuer 10 monstres en une journée.",
                "Sanguinaire",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_intouchable",
                "Intouchable",
                "Tuer 5 monstres sans subir de dégâts.",
                "Intouchable",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_doom_slayer",
                "DOOM SLAYER",
                "Tuer 30 monstres en une journée.",
                "DOOM SLAYER",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Impossible,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_dernier_souffle",
                "Dernier souffle",
                "Tuer un monstre avec 20 PV ou moins.",
                "Dernier souffle",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_the_last_of_us",
                "The last of us",
                "Tuer un monstre en étant le dernier survivant.",
                "The last of us",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_1v9_carry",
                "1V9 Carry",
                "Tuer 10 monstres en étant le dernier survivant.",
                "1V9 Carry",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_palpatine",
                "Palpatine",
                "Tuer un monstre étourdi.",
                "Palpatine",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_hitman47",
                "Hitman47",
                "Tuer une fois chaque monstre tuable du jeu.",
                "Hitman47",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_terminator",
                "Terminator",
                "Tuer 5 fois chaque monstre tuable du jeu.",
                "Terminator",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Impossible,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_godslayer",
                "GodSlayer",
                "Tuer 10 fois chaque monstre tuable du jeu.",
                "GodSlayer",
                AchievementVisibility.Classic,
                "",
                AchievementRarity.Impossible,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_bodyguard",
                "BodyGuard",
                "Tuer un monstre qui a blessé un allié.",
                "BodyGuard",
                AchievementVisibility.Hint,
                "On ne touche pas à mes amis.",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_vengeance",
                "Vengeance",
                "Tuer un monstre qui a tué un allié.",
                "Vengeance",
                AchievementVisibility.Hint,
                "Une vie pour une vie.",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_john_wick",
                "John Wick",
                "Tuer un Bracken qui a tué un allié.",
                "John Wick",
                AchievementVisibility.Hint,
                "Il n'aurait jamais dû toucher à ton ami…",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_boba_fett",
                "Boba Fett",
                "Tuer un ennemi dans les 10 secondes suivant l'utilisation d'un jetpack.",
                "Boba Fett",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_baisse_les_yeux",
                "Baisse les yeux",
                "Rendre furieux un Bracken.",
                "Baisse les yeux",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_casse_noisette",
                "Casse-noisette",
                "Tuer un Nutcracker sans subir de dégâts.",
                "Casse-noisette",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Hard,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_0_iq",
                "0 IQ",
                "Tuer un coéquipier.",
                "0 IQ",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Easy,
                AchievementCategory.Kills
            );

            yield return new AchievementDefinition(
                "kill_ange_guardien",
                "Ange guardien",
                "Sauver un allié d'un Snare Flea.",
                "Ange guardien",
                AchievementVisibility.Secret,
                "",
                AchievementRarity.Medium,
                AchievementCategory.Kills
            );
        }
    }
}