using System.Collections.Generic;
using LethalLegends.Tracking;

namespace LethalLegends.Achievements.Catalog
{
    public static class ScrapEconomyAchievements
    {
        public static IEnumerable<AchievementDefinition> GetAll()
        {
            // ====================================================
            // TOTAL SCRAP PICKUP
            // ====================================================

            yield return Create(
                "scrap_debutant",
                "Débutant",
                "Ramasser 1 scrap.",
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "scrap_goblin",
                "Goblin",
                "Ramasser 100 scraps.",
                AchievementRarity.Medium,
                ProgressKeys.TotalScrapPickedUp,
                100,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "scrap_the_collector",
                "The Collector",
                "Ramasser 1 000 scraps.",
                AchievementRarity.Hard,
                ProgressKeys.TotalScrapPickedUp,
                1000,
                visibility: AchievementVisibility.Classic
            );

            // ====================================================
            // SCRAP VALUE
            // ====================================================

            yield return Create(
                "scrap_bonne_pioche",
                "Bonne pioche",
                "Ramasser un scrap valant plus de 100 crédits."
            );

            yield return Create(
                "scrap_ticket_gagnant",
                "Ticket Gagnant",
                "Ramasser un scrap valant plus de 150 crédits.",
                AchievementRarity.Medium
            );

            // ====================================================
            // SPECIFIC SCRAP
            // ====================================================

            yield return Create(
                "scrap_gold_digger",
                "Gold Digger",
                "Ramasser un lingot d'or."
            );

            yield return Create(
                "scrap_carrefour",
                "Carrefour",
                "Ramasser une caisse enregistreuse."
            );

            yield return Create(
                "scrap_maudit",
                "Maudit",
                "Ramasser un masque."
            );

            // ====================================================
            // DAILY SCRAP PICKUP
            // ====================================================

            yield return Create(
                "scrap_ramasseur",
                "Ramasseur",
                "Ramasser 10 scraps en une journée.",
                AchievementRarity.Easy,
                ProgressKeys.BestDailyScrapPickup,
                10
            );

            yield return Create(
                "scrap_pac_man",
                "Pac-Man",
                "Ramasser 20 scraps en une journée.",
                AchievementRarity.Medium,
                ProgressKeys.BestDailyScrapPickup,
                20
            );

            yield return Create(
                "scrap_aspirateur_dyson",
                "Aspirateur Dyson",
                "Ramasser 30 scraps en une journée.",
                AchievementRarity.Hard,
                ProgressKeys.BestDailyScrapPickup,
                30
            );

            yield return Create(
                "scrap_collectionneur",
                "Collectionneur",
                "Ramasser 50 scraps en une journée.",
                AchievementRarity.Impossible,
                ProgressKeys.BestDailyScrapPickup,
                50
            );

            // ====================================================
            // SCRAP INVENTORY
            // ====================================================

            yield return Create(
                "scrap_mains_pleines",
                "Mains pleines",
                "Porter 4 scraps simultanément."
            );

            yield return Create(
                "scrap_atlas",
                "Atlas",
                "Porter plus de 100 livres de scrap.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_rolex",
                "Rolex",
                "Remplir entièrement son inventaire de scraps valant plus de 50 crédits chacun.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_louis_vuitton",
                "Louis Vuitton",
                "Terminer une journée avec son inventaire rempli de scraps valant chacun plus de 100 crédits.",
                AchievementRarity.Hard
            );

            // ====================================================
            // TOTAL SCRAP VALUE
            // ====================================================

            yield return Create(
                "scrap_salarie",
                "Salarié",
                "Collecter 1 000 crédits de scrap.",
                AchievementRarity.Easy,
                ProgressKeys.TotalScrapValue,
                1000
            );

            yield return Create(
                "scrap_patron",
                "Patron",
                "Collecter 10 000 crédits de scrap.",
                AchievementRarity.Medium,
                ProgressKeys.TotalScrapValue,
                10000
            );

            yield return Create(
                "scrap_midas",
                "Midas",
                "Collecter 100 000 crédits de scrap.",
                AchievementRarity.Hard,
                ProgressKeys.TotalScrapValue,
                100000
            );

            // ====================================================
            // DAILY SCRAP VALUE
            // ====================================================

            yield return Create(
                "scrap_businessman",
                "BusinessMan",
                "Ramener 200 crédits de scrap en une journée.",
                AchievementRarity.Medium,
                ProgressKeys.BestRoundScrapValue,
                200
            );

            yield return Create(
                "scrap_la_casa_de_papel",
                "La Casa de Papel",
                "Ramener 500 crédits de scrap en une journée.",
                AchievementRarity.Medium,
                ProgressKeys.BestRoundScrapValue,
                500
            );

            yield return Create(
                "scrap_oceans_eleven",
                "Ocean's Eleven",
                "Ramener 1 000 crédits de scrap en une journée.",
                AchievementRarity.Hard,
                ProgressKeys.BestRoundScrapValue,
                1000
            );

            yield return Create(
                "scrap_tuxedo_winnie_the_pooh",
                "Tuxedo Winnie The Pooh",
                "Ramener 2 000 crédits de scrap en une journée.",
                AchievementRarity.Impossible,
                ProgressKeys.BestRoundScrapValue,
                2000
            );

            // ====================================================
            // CONTEXTUAL SCRAP DELIVERY
            // ====================================================

            yield return Create(
                "scrap_houdini",
                "Houdini",
                "Ramener un scrap sans subir de dégâts depuis le début de la journée.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_miracule",
                "Miraculé",
                "Ramener un scrap avec moins de 20 PV.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_james_bond",
                "James Bond",
                "Ramener 500 crédits de scrap en une journée sans subir de dégâts.",
                AchievementRarity.Hard
            );

            yield return Create(
                "scrap_the_immortal",
                "The Immortal",
                "Collecter 10 000 crédits de scrap sans mourir.",
                AchievementRarity.Impossible,
                ProgressKeys.ScrapValueWithoutDeath,
                10000
            );

            // ====================================================
            // PURCHASES
            // ====================================================

            yield return Create(
                "scrap_client",
                "Client",
                "Dépenser 100 crédits.",
                AchievementRarity.Easy,
                ProgressKeys.TotalCreditsSpent,
                100
            );

            yield return Create(
                "scrap_acheteur_compulsif",
                "Acheteur compulsif",
                "Dépenser 1 000 crédits.",
                AchievementRarity.Medium,
                ProgressKeys.TotalCreditsSpent,
                1000
            );

            yield return Create(
                "scrap_loup_de_wall_street",
                "Le Loup de Wall Street",
                "Dépenser 50 000 crédits.",
                AchievementRarity.Hard,
                ProgressKeys.TotalCreditsSpent,
                50000
            );

            yield return Create(
                "scrap_premier_achat",
                "Premier achat",
                "Acheter son premier objet dans le terminal."
            );

            yield return Create(
                "scrap_choix_eclaire",
                "Choix éclairé",
                "Acheter une lampe torche."
            );

            yield return Create(
                "scrap_yorrick",
                "Yorrick",
                "Acheter une pelle."
            );

            yield return Create(
                "scrap_amazon_prime",
                "Amazon Prime",
                "Acheter 10 objets en une seule commande.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_black_friday",
                "Blck Friday",
                "Dépenser 2 000 crédits en une seule commande.",
                AchievementRarity.Hard
            );

            // ====================================================
            // SALES
            // ====================================================

            yield return Create(
                "scrap_smicard",
                "Smicard",
                "Vendre son premier scrap.",
                AchievementRarity.Easy,
                ProgressKeys.TotalScrapSold,
                1
            );

            yield return Create(
                "scrap_le_bon_coin",
                "Le Bon Coin",
                "Vendre 100 scraps.",
                AchievementRarity.Medium,
                ProgressKeys.TotalScrapSold,
                100
            );

            yield return Create(
                "scrap_walter_white",
                "Walter White",
                "Vendre 1 000 scraps.",
                AchievementRarity.Hard,
                ProgressKeys.TotalScrapSold,
                1000
            );

            yield return Create(
                "scrap_radin",
                "Radin",
                "Vendre un scrap valant moins de 5 crédits."
            );

            yield return Create(
                "scrap_dealer",
                "Dealer",
                "Vendre plus de 500 crédits de scrap en une fois.",
                AchievementRarity.Medium
            );

            // ====================================================
            // QUOTAS & WEALTH
            // ====================================================

            yield return Create(
                "scrap_stagiaire",
                "Stagiaire",
                "Réussir 1 quota.",
                AchievementRarity.Easy,
                ProgressKeys.TotalCompletedQuotas,
                1,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "scrap_cdi",
                "CDI",
                "Réussir 5 quotas.",
                AchievementRarity.Medium,
                ProgressKeys.TotalCompletedQuotas,
                5,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "scrap_ceo",
                "CEO de la Company",
                "Réussir 20 quotas.",
                AchievementRarity.Hard,
                ProgressKeys.TotalCompletedQuotas,
                20,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "scrap_rsa",
                "RSA",
                "Atteindre exactement 0 crédit."
            );

            yield return Create(
                "scrap_nouveau_riche",
                "Nouveau riche",
                "Posséder plus de 1 000 crédits.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_capitaliste",
                "Capitaliste",
                "Posséder plus de 5 000 crédits.",
                AchievementRarity.Hard
            );

            yield return Create(
                "scrap_jeff_bezos",
                "Jeff Bezos",
                "Posséder plus de 10 000 crédits.",
                AchievementRarity.Impossible
            );

            yield return Create(
                "scrap_no_limit",
                "No Limit",
                "Dépasser le quota de 200 %.",
                AchievementRarity.Medium
            );

            yield return Create(
                "scrap_sans_limites",
                "Sans limites",
                "Dépasser le quota de 500 %.",
                AchievementRarity.Hard
            );

            yield return Create(
                "scrap_overkill",
                "OverKill",
                "Dépasser le quota de 1 000 %.",
                AchievementRarity.Impossible
            );

            yield return Create(
                "scrap_employe_du_mois",
                "Employé du mois",
                "Atteindre un quota de 1 000 crédits.",
                AchievementRarity.Hard
            );

            yield return Create(
                "scrap_plot_armor",
                "Plot Armor",
                "Réussir 5 quotas consécutifs sans mourir.",
                AchievementRarity.Hard,
                ProgressKeys.QuotasWithoutDeath,
                5
            );

            yield return Create(
                "scrap_pro_player",
                "Pro Player",
                "Réussir 10 quotas consécutifs sans mourir.",
                AchievementRarity.Impossible,
                ProgressKeys.QuotasWithoutDeath,
                10
            );

            yield return Create(
                "scrap_mathematicien",
                "Mathématicien",
                "Vendre exactement la valeur demandée par le quota.",
                AchievementRarity.Hard
            );

            yield return Create(
                "scrap_banque_de_france",
                "Banque de France",
                "Terminer une journée avec plus de 500 crédits de scrap dans le vaisseau.",
                AchievementRarity.Medium
            );

            // ====================================================
            // COLLECTIONS
            // ====================================================

            yield return Create(
                "scrap_professeur_chen",
                "Professeur Chen",
                "Ramasser au moins un exemplaire de chaque type de scrap vanilla.",
                AchievementRarity.Hard,
                ProgressKeys.LifetimeScrapTypesCount,
                ScrapCatalog.TotalCount,
                visibility: AchievementVisibility.Classic
            );

            yield return Create(
                "scrap_gotta_catch_them_all",
                "Gotta Catch Them All",
                "Ramasser tous les types de scrap vanilla au cours d'une seule partie.",
                AchievementRarity.Impossible,
                ProgressKeys.RunScrapTypesCount,
                ScrapCatalog.TotalCount,
                visibility: AchievementVisibility.Hint,
                hint: "Une collection complète en une seule aventure."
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
                AchievementCategory.ScrapEconomy,
                progressKey: progressKey,
                progressTarget: progressTarget
            );
        }
    }
}