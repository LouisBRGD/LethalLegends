using LethalLegends.Achievements;
using UnityEngine;
using System.Collections.Generic;

namespace LethalLegends.Tracking
{
    public static class KillTracker
    {
        private static int dailyKills;
        private static readonly string[] RequiredEnemies =
            {
                "FlowermanAI",
                "SandSpiderAI",
                "ButlerEnemyAI",
                "HoarderBugAI",
                "MaskedPlayerEnemy",
                "NutcrackerEnemyAI",
                "CentipedeAI",
                "CrawlerAI",
                "BaboonBirdAI",
                "MouthDogAI",
                "PumaAI",
                "ForestGiantAI",
                "GiantKiwiAI",
                "BushWolfEnemy",
                "DoublewingAI"
            };
        private static int lastSurvivorKills;
        public static int DailyKills => dailyKills;
        public static int LastSurvivorKills => lastSurvivorKills;
        private static int damageVersion;
        private static readonly Dictionary<EnemyAI, int> NutcrackerFights = new();
        private static float lastJetpackUseTime = float.NegativeInfinity;
        private static int killsWithoutDamage;
        private static float lastKillTime = float.NegativeInfinity;
        // ============================================================
        // KILL TRACKING
        // Persistent counters for enemy and weapon achievements
        // ============================================================

        public static void RecordKill(string enemyId, string weaponId)
        {
            AchievementProgressManager.Increment(
                ProgressKeys.TotalKills
            );

            AchievementProgressManager.Increment(
                ProgressKeys.KillsByEnemy(enemyId)
            );

            AchievementProgressManager.AddToCollection(
                ProgressKeys.UniqueEnemiesKilled,
                enemyId
            );

            if (!string.IsNullOrWhiteSpace(weaponId))
            {
                AchievementProgressManager.Increment(
                    ProgressKeys.KillsByWeapon(weaponId)
                );
            }

            long totalKills =
                AchievementProgressManager.GetCounter(
                    ProgressKeys.TotalKills
                );

            long enemyKills =
                AchievementProgressManager.GetCounter(
                    ProgressKeys.KillsByEnemy(enemyId)
                );

            int uniqueEnemies =
                AchievementProgressManager.GetCollectionCount(
                    ProgressKeys.UniqueEnemiesKilled
                );

            CheckEnemyAchievements(enemyId, enemyKills);
            CheckWeaponAchievements(enemyId, weaponId);
            CheckContextualAchievements();
            CheckEnemyMasteryAchievements();

            LethalLegendsPlugin.Log.LogInfo(
                $"[KILL][TRACKER] Enemy={enemyId} | " +
                $"Weapon={weaponId} | Total={totalKills} | " +
                $"ByEnemy={enemyKills} | UniqueEnemies={uniqueEnemies}"
            );
        }

        // ============================================================
        // ENEMY ACHIEVEMENT THRESHOLDS
        // ============================================================

        private static void CheckEnemyAchievements(
            string enemyId,
            long enemyKills)
        {
            switch (enemyId)
            {
                // ====================================================
                // HOARDING BUG
                // ====================================================

                case "HoarderBugAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_voleur_vole");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_braqueur_de_banque");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_yipee");

                    break;

                // ====================================================
                // BRACKEN
                // ====================================================

                case "FlowermanAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_chasseur_de_l_ombre");

                    UnlockAtThreshold(
                        enemyKills, 5, "kill_briseur_de_nuques");

                    UnlockAtThreshold(
                        enemyKills, 50, "kill_i_am_the_danger");

                    break;

                // ====================================================
                // BUNKER SPIDER
                // ====================================================

                case "SandSpiderAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_ennemi_des_petites_betes");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_arachnicide");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_empereur_d_aragog");

                    break;

                // ====================================================
                // BUTLER
                // ====================================================

                case "ButlerEnemyAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_licenciement_abusif");

                    UnlockAtThreshold(
                        enemyKills, 5, "kill_bourreau_des_domestiques");

                    UnlockAtThreshold(
                        enemyKills, 50, "kill_seigneur_des_rsaistes");

                    break;

                // ====================================================
                // MASKED
                // ====================================================

                case "MaskedPlayerEnemy":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_meurtrier");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_tueur_en_serie");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_dexter");

                    break;

                // ====================================================
                // NUTCRACKER
                // ====================================================

                case "NutcrackerEnemyAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_premiere_danse");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_la_valse_des_flocons");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_tchaikovski");

                    break;

                // ====================================================
                // SNARE FLEA
                // ====================================================

                case "CentipedeAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_epouilleur");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_anti_parasitaire");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_sa_majeste_des_mouches");

                    break;

                // ====================================================
                // THUMPER
                // ====================================================

                case "CrawlerAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_croche_patte");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_briseur_de_jambes");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_usain_bolt");

                    break;

                // ====================================================
                // BABOON HAWK
                // ====================================================

                case "BaboonBirdAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_ornithologue");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_chasseur_de_piafs");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_alfred_hitchcock");

                    break;

                // ====================================================
                // EYELESS DOG
                // ====================================================

                case "MouthDogAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_silencieux");

                    UnlockAtThreshold(
                        enemyKills, 5, "kill_dresseur_de_chiens");

                    UnlockAtThreshold(
                        enemyKills, 25, "kill_la_mort_silencieuse");

                    break;
                // ====================================================
                // FEIOPAR
                // ====================================================

                case "PumaAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_chatcripant");

                    UnlockAtThreshold(
                        enemyKills, 5, "kill_potit_chat");

                    UnlockAtThreshold(
                        enemyKills, 25, "kill_uwucat");

                    break;

                // ====================================================
                // FOREST KEEPER
                // ====================================================

                case "ForestGiantAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_bucheron");

                    UnlockAtThreshold(
                        enemyKills, 5, "kill_deforestation");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_pyromane");

                    break;

                // ====================================================
                // GIANT SAPSUCKER
                // ====================================================

                case "GiantKiwiAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_tueur_professionnel");

                    break;

                // ====================================================
                // KIDNAPPER FOX
                // ====================================================

                case "BushWolfEnemy":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_dora_l_exploratrice");

                    UnlockAtThreshold(
                        enemyKills, 5, "kill_chasseur_de_renards");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_feunard");

                    break;

                // ====================================================
                // MANTICOIL
                // ====================================================

                case "DoublewingAI":
                    UnlockAtThreshold(
                        enemyKills, 1, "kill_chasseur_de_pigeons");

                    UnlockAtThreshold(
                        enemyKills, 10, "kill_terreur_du_ciel");

                    UnlockAtThreshold(
                        enemyKills, 100, "kill_angry_bird");

                    break;

            }
        }

        // ============================================================
        // WEAPON ACHIEVEMENT THRESHOLDS
        // ============================================================

        private static void CheckWeaponAchievements(
            string enemyId,
            string weaponId)
        {
            if (string.IsNullOrWhiteSpace(weaponId))
                return;

            long weaponKills =
                AchievementProgressManager.GetCounter(
                    ProgressKeys.KillsByWeapon(weaponId));

            switch (weaponId)
            {
                case "shovel":
                    UnlockAtThreshold(
                        weaponKills, 1, "kill_bonk");

                    break;

                case "stop_sign":
                    UnlockAtThreshold(
                        weaponKills, 1, "kill_agent_de_circulation");

                    break;

                case "knife":
                    UnlockAtThreshold(
                        weaponKills, 1, "kill_psycho");

                    break;

                case "shotgun":
                    if (enemyId == "NutcrackerEnemyAI")
                    {
                        UnlockAtThreshold(
                            weaponKills, 1, "kill_contre_uno");
                    }

                    UnlockAtThreshold(
                        weaponKills, 100, "kill_sniper");

                    break;

                case "easter_egg":
                    UnlockAtThreshold(
                        weaponKills, 1, "kill_joyeuses_paques");

                    break;

                case "landmine":
                    UnlockAtThreshold(
                        weaponKills, 1, "kill_terrain_mine");

                    break;
            }
        }

        private static void CheckEnemyMasteryAchievements()
        {
            if (HasKilledEveryEnemy(1))
            {
                AchievementManager.Unlock("kill_hitman47");
            }

            if (HasKilledEveryEnemy(5))
            {
                AchievementManager.Unlock("kill_terminator");
            }

            if (HasKilledEveryEnemy(10))
            {
                AchievementManager.Unlock("kill_godslayer");
            }
        }

        private static bool HasKilledEveryEnemy(int requiredKills)
        {
            foreach (string enemyId in RequiredEnemies)
            {
                long kills = AchievementProgressManager.GetCounter(
                    ProgressKeys.KillsByEnemy(enemyId));

                if (kills < requiredKills)
                    return false;
            }

            return true;
        }

        // ============================================================
        // CONTEXTUAL KILL TRACKING
        // ============================================================

        public static void ResetRound()
        {
            dailyKills = 0;
            lastSurvivorKills = 0;
            NutcrackerFights.Clear();
            damageVersion = 0;
            killsWithoutDamage = 0;
            lastJetpackUseTime = float.NegativeInfinity;
            lastKillTime = float.NegativeInfinity;

            LethalLegendsPlugin.Log.LogInfo(
                "[KILL][ROUND] Contextual tracking reset");
        }

        public static void ResetDamageStreak()
        {
            killsWithoutDamage = 0;
            damageVersion++;

            LethalLegendsPlugin.Log.LogInfo(
                "[KILL][DAMAGE] Kill streak reset");
        }

        public static void RecordStunnedEnemyKill()
        {
            AchievementManager.Unlock("kill_palpatine");

            LethalLegendsPlugin.Log.LogInfo(
                "[KILL][STUN] Stunned enemy killed");
        }

        private static void CheckContextualAchievements()
        {
            dailyKills++;
            CheckPlayerStateAchievements();
            killsWithoutDamage++;

            // Daily kills
            UnlockAtThreshold(
                dailyKills, 3, "kill_triple_kill");

            UnlockAtThreshold(
                dailyKills, 5, "kill_penta_kill");

            UnlockAtThreshold(
                dailyKills, 10, "kill_sanguinaire");

            UnlockAtThreshold(
                dailyKills, 30, "kill_doom_slayer");

            // Kills without damage
            UnlockAtThreshold(
                killsWithoutDamage, 5, "kill_intouchable");

            // Two kills within 10 seconds
            float currentTime = Time.time;
            if (currentTime - lastJetpackUseTime <= 10f)
            {
                AchievementManager.Unlock("kill_boba_fett");
            }
            if (currentTime - lastKillTime <= 10f)
            {
                AchievementManager.Unlock("kill_nettoyeur");
            }

            lastKillTime = currentTime;

            LethalLegendsPlugin.Log.LogInfo(
                $"[KILL][CONTEXT] Daily={dailyKills} | " +
                $"WithoutDamage={killsWithoutDamage}");
        }

        // ============================================================
        // SHARED HELPERS
        // ============================================================

        private static void UnlockAtThreshold(
            long kills,
            long threshold,
            string achievementId)
        {
            if (kills >= threshold &&
                !AchievementManager.IsUnlocked(achievementId))
            {
                AchievementManager.Unlock(achievementId);
            }
        }

        private static void CheckPlayerStateAchievements()
        {
            var player = GameNetworkManager.Instance
                ?.localPlayerController;

            var round = StartOfRound.Instance;

            if (player == null || round == null || player.isPlayerDead)
                return;

            // Dernier souffle
            if (player.health <= 20)
            {
                AchievementManager.Unlock("kill_dernier_souffle");
            }

            // Last survivor - multiplayer only
            if (round.connectedPlayersAmount > 0 &&
                round.livingPlayers == 1)
            {
                lastSurvivorKills++;

                AchievementManager.Unlock("kill_the_last_of_us");

                UnlockAtThreshold(
                    lastSurvivorKills, 10, "kill_1v9_carry");

                LethalLegendsPlugin.Log.LogInfo(
                    $"[KILL][SURVIVOR] Kills={lastSurvivorKills}");
            }
        }

        public static void RecordJetpackUse()
        {
            lastJetpackUseTime = Time.time;
        }

        public static void RecordNutcrackerHit(EnemyAI enemy)
        {
            if (enemy is not NutcrackerEnemyAI)
                return;

            if (!NutcrackerFights.ContainsKey(enemy))
            {
                NutcrackerFights.Add(enemy, damageVersion);
            }
        }

        public static void CheckNutcrackerKill(EnemyAI enemy)
        {
            if (enemy is not NutcrackerEnemyAI)
                return;

            if (!NutcrackerFights.TryGetValue(
                enemy, out int initialDamageVersion))
                return;

            NutcrackerFights.Remove(enemy);

            if (initialDamageVersion == damageVersion)
            {
                AchievementManager.Unlock("kill_casse_noisette");
            }
        }
    }
}