using System.Collections;
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using UnityEngine;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    public static class DeathAchievementPatches
    {
        private static PlayerControllerB? LocalPlayer =>
            GameNetworkManager.Instance?.localPlayerController;

        private static bool IsLocalPlayerAlive()
        {
            PlayerControllerB? player = LocalPlayer;
            return player != null && !player.isPlayerDead;
        }

        private static bool WasLocalPlayerAlive(Collider other)
        {
            if (other == null)
                return false;

            PlayerControllerB player = other.gameObject.GetComponent<PlayerControllerB>();
            return player != null && player == LocalPlayer && !player.isPlayerDead;
        }

        private static void UnlockMonsterDeath(string monsterName, string achievementId)
        {
            LethalLegendsPlugin.Log.LogInfo($"[MONSTER] Death by {monsterName} confirmed!");
            if (achievementId != "death_ramasseur_de_savonnette")
            {
                DeathResolver.ReportDeathType(achievementId);
            }
            AchievementManager.Unlock(achievementId);
        }

        private static void CheckMonsterDeath(
            Collider other,
            bool wasAlive,
            string monsterName,
            string achievementId)
        {
            if (!wasAlive || other == null)
                return;

            PlayerControllerB player = other.gameObject.GetComponent<PlayerControllerB>();
            if (player != null && player.isPlayerDead)
                UnlockMonsterDeath(monsterName, achievementId);
        }

        private static void CheckLocalPlayerDeath(
            bool wasAlive,
            string monsterName,
            string achievementId)
        {
            if (wasAlive && LocalPlayer != null && LocalPlayer.isPlayerDead)
                UnlockMonsterDeath(monsterName, achievementId);
        }


        // ==========================================
        // SHARED ANIMATION DEATH TRACKING
        // ==========================================

        private static PlayerControllerB? GetLocalPlayerById(int playerId)
        {
            PlayerControllerB? player = LocalPlayer;

            if (player == null || player.playerClientId != (ulong)playerId)
                return null;

            return player;
        }

        // ============================================================
        // SHARED COROUTINE DEATH TRACKING
        // ============================================================
        private static IEnumerator TrackMonsterAnimationDeath(
            IEnumerator original,
            System.Func<PlayerControllerB?> getTarget,
            string monsterName,
            string achievementId)
        {
            PlayerControllerB? target = getTarget();

            bool canTrack =
                target != null &&
                target == LocalPlayer &&
                !target.isPlayerDead;

            while (true)
            {
                bool wasAlive =
                    canTrack &&
                    target != null &&
                    target == LocalPlayer &&
                    !target.isPlayerDead;

                bool hasNext = original.MoveNext();

                if (wasAlive && target != null && target.isPlayerDead)
                {
                    UnlockMonsterDeath(monsterName, achievementId);
                    canTrack = false;
                }
                else if (!wasAlive)
                {
                    canTrack = false;
                }

                if (!hasNext)
                    yield break;

                yield return original.Current;
            }
        }


        // THUMPER
        [HarmonyPatch(typeof(CrawlerAI), "OnCollideWithPlayer")]
        public static class ThumperPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Thumper", "death_skill_issue");
            }
        }

        // BABOON HAWK
        [HarmonyPatch(typeof(BaboonBirdAI), "OnCollideWithPlayer")]
        public static class BaboonHawkPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Baboon Hawk", "death_pigeon");
            }
        }

        // BUNKER SPIDER
        [HarmonyPatch(typeof(SandSpiderAI), "OnCollideWithPlayer")]
        public static class BunkerSpiderPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Bunker Spider", "death_arachnophobe");
            }
        }

        // HOARDING BUG
        [HarmonyPatch(typeof(HoarderBugAI), "OnCollideWithPlayer")]
        public static class HoardingBugPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Hoarding Bug", "death_victime_de_racket");
            }
        }

        // COIL-HEAD
        [HarmonyPatch(typeof(SpringManAI), "OnCollideWithPlayer")]
        public static class CoilHeadPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Coil-Head", "death_high_ping");
            }
        }

        // HYGRODERE
        [HarmonyPatch(typeof(BlobAI), "OnCollideWithPlayer")]
        public static class HygroderePatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Hygrodere", "death_oups_j_ai_glisse");
            }
        }

        // SPORE LIZARD
        [HarmonyPatch(typeof(PufferAI), "OnCollideWithPlayer")]
        public static class SporeLizardPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Spore Lizard", "death_mort_de_honte");
            }
        }

        // BUTLER
        [HarmonyPatch(typeof(ButlerEnemyAI), "OnCollideWithPlayer")]
        public static class ButlerPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Butler", "death_vire_pour_faute_grave");
            }
        }

        // BARBER
        [HarmonyPatch(typeof(ClaySurgeonAI), "OnCollideWithPlayer")]
        public static class BarberPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Barber", "death_degrade_a_blanc");
            }
        }

        // MASK HORNETS
        [HarmonyPatch(typeof(ButlerBeesEnemyAI), "OnCollideWithPlayer")]
        public static class MaskHornetsPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Mask Hornets", "death_piqure_de_rappel");
            }
        }

        // KIDNAPPER FOX
        [HarmonyPatch(typeof(BushWolfEnemy), "OnCollideWithPlayer")]
        public static class KidnapperFoxPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Kidnapper Fox", "death_enfant_perdu");
            }
        }

        // FEIOPAR
        [HarmonyPatch(typeof(PumaAI), "OnCollideWithPlayer")]
        public static class FeioparPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Feiopar", "death_litiere_humaine");
            }
        }

        // CADAVER BLOOM
        [HarmonyPatch(typeof(CadaverBloomAI), "OnCollideWithPlayer")]
        public static class CadaverBloomPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Collider other, out bool __state)
            {
                __state = WasLocalPlayerAlive(other);
            }

            [HarmonyPostfix]
            private static void Postfix(Collider other, bool __state)
            {
                CheckMonsterDeath(other, __state, "Cadaver Bloom", "death_compost_humain");
            }
        }

        // SNARE FLEA
        [HarmonyPatch(typeof(CentipedeAI), "DamagePlayerOnIntervals")]
        public static class SnareFleaPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                CheckLocalPlayerDeath(__state, "Snare Flea", "death_sac_a_puce");
            }
        }

        // CIRCUIT BEES
        [HarmonyPatch(typeof(RedLocustBees), "BeeKillPlayerOnLocalClient")]
        public static class CircuitBeesPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                CheckLocalPlayerDeath(__state, "Circuit Bees", "death_winnie_l_ourson");
            }
        }

        // GIANT SAPSUCKER
        [HarmonyPatch(typeof(GiantKiwiAI), "AnimationEventB")]
        public static class GiantSapsuckerPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                CheckLocalPlayerDeath(__state, "Giant Sapsucker", "death_donneur_universel");
            }
        }

        // OLD BIRD - STOMP
        [HarmonyPatch(typeof(RadMechAI), "Stomp")]
        public static class OldBirdPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                CheckLocalPlayerDeath(__state, "Old Bird", "death_cible_d_entrainement");
            }
        }

        // OLD BIRD - FLAMETHROWER
        // The kill can occur after the coroutine starts, so check after each step.
        [HarmonyPatch(typeof(RadMechAI), "TorchPlayerAnimation")]
        public static class OldBirdTorchPatch
        {
            [HarmonyPostfix]
            private static void Postfix(RadMechAI __instance, ref IEnumerator __result)
            {
                if (__result != null)
                    __result = TrackTorchDeath(__instance, __result);
            }

            private static IEnumerator TrackTorchDeath(RadMechAI oldBird, IEnumerator original)
            {
                PlayerControllerB target = oldBird.inSpecialAnimationWithPlayer;
                bool wasAlive = target != null && target == LocalPlayer && !target.isPlayerDead;

                while (original.MoveNext())
                {
                    if (wasAlive && target != null && target.isPlayerDead)
                    {
                        UnlockMonsterDeath("Old Bird (flamethrower)", "death_cible_d_entrainement");
                        wasAlive = false;
                    }

                    yield return original.Current;
                }

                if (wasAlive && target != null && target.isPlayerDead)
                    UnlockMonsterDeath("Old Bird (flamethrower)", "death_cible_d_entrainement");
            }
        }


        // ==========================================
        // OLD BIRD — ROCKETS AND CHARGE
        // ==========================================

        [HarmonyPatch(typeof(Landmine), "SpawnExplosion")]
        public static class OldBirdExplosionPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(
                float killRange,
                float physicsForce,
                bool __state)
            {
                bool isRocket =
                    killRange == 1f &&
                    (physicsForce == 65f || physicsForce == 35f);

                bool isCharge =
                    killRange == 2f &&
                    physicsForce == 45f;

                if (!isRocket && !isCharge)
                    return;

                CheckLocalPlayerDeath(
                    __state,
                    isRocket ? "Old Bird (rocket)" : "Old Bird (charge)",
                    "death_cible_d_entrainement"
                );
            }
        }



        // ==========================================
        // NUTCRACKER — SHOTGUN
        // ==========================================

        [HarmonyPatch(typeof(ShotgunItem), "ShootGun")]
        public static class NutcrackerPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(
                ShotgunItem __instance,
                bool __state)
            {
                if (!__instance.isHeldByEnemy)
                    return;

                CheckLocalPlayerDeath(
                    __state,
                    "Nutcracker",
                    "death_cervelle_sans_plomb"
                );
            }
        }


        // ==========================================
        // NUTCRACKER — KICK
        // ==========================================

        [HarmonyPatch(typeof(NutcrackerEnemyAI), "LegKickPlayer")]
        public static class NutcrackerKickPatch
        {
            [HarmonyPrefix]
            private static void Prefix(int playerId, out bool __state)
            {
                PlayerControllerB? player = GetLocalPlayerById(playerId);

                __state = player != null && !player.isPlayerDead;
            }

            [HarmonyPostfix]
            private static void Postfix(int playerId, bool __state)
            {
                PlayerControllerB? player = GetLocalPlayerById(playerId);

                if (!__state || player == null || !player.isPlayerDead)
                    return;

                UnlockMonsterDeath(
                    "Nutcracker (kick)",
                    "death_cervelle_sans_plomb"
                );
            }
        }

        // ==========================================
        // BRACKEN
        // ==========================================

        [HarmonyPatch(typeof(FlowermanAI), "killAnimation")]
        public static class BrackenPatch
        {
            [HarmonyPostfix]
            private static void Postfix(
                FlowermanAI __instance,
                ref IEnumerator __result)
            {
                if (__result == null)
                    return;

                __result = TrackMonsterAnimationDeath(
                    __result,
                    () => __instance.inSpecialAnimationWithPlayer,
                    "Bracken",
                    "death_crack"
                );
            }
        }


        // ==========================================
        // EYELESS DOG
        // ==========================================

        [HarmonyPatch(typeof(MouthDogAI), "KillPlayer")]
        public static class EyelessDogPatch
        {
            [HarmonyPostfix]
            private static void Postfix(
                int playerId,
                ref IEnumerator __result)
            {
                if (__result == null)
                    return;

                __result = TrackMonsterAnimationDeath(
                    __result,
                    () => GetLocalPlayerById(playerId),
                    "Eyeless Dog",
                    "death_ferme_ta_gueule"
                );
            }
        }

        // ==========================================
        // FOREST KEEPER — EATEN
        // ==========================================

        [HarmonyPatch(typeof(ForestGiantAI), "EatPlayerAnimation")]
        public static class ForestKeeperEatPatch
        {
            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB playerBeingEaten,
                ref IEnumerator __result)
            {
                if (__result == null)
                    return;

                __result = TrackMonsterAnimationDeath(
                    __result,
                    () => playerBeingEaten,
                    "Forest Keeper",
                    "death_happy_meal"
                );
            }
        }

        // ==========================================
        // FOREST KEEPER — CRUSHED
        // ==========================================

        [HarmonyPatch(typeof(ForestGiantAI), "AnimationEventA")]
        public static class ForestKeeperCrushPatch
        {
            [HarmonyPrefix]
            private static void Prefix(out bool __state)
            {
                __state = IsLocalPlayerAlive();
            }

            [HarmonyPostfix]
            private static void Postfix(bool __state)
            {
                CheckLocalPlayerDeath(
                    __state,
                    "Forest Keeper",
                    "death_happy_meal"
                );
            }
        }



        // ==========================================
        // MASKED
        // ==========================================

        [HarmonyPatch(typeof(MaskedPlayerEnemy), "FinishKillAnimation")]
        public static class MaskedPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                MaskedPlayerEnemy __instance,
                bool killedPlayer,
                out PlayerControllerB? __state)
            {
                PlayerControllerB? player =
                    __instance.inSpecialAnimationWithPlayer;

                __state =
                    killedPlayer && player == LocalPlayer
                        ? player
                        : null;
            }

            [HarmonyPostfix]
            private static void Postfix(PlayerControllerB? __state)
            {
                if (__state == null || !__state.isPlayerDead)
                    return;

                UnlockMonsterDeath(
                    "Masked",
                    "death_prankex"
                );
            }
        }



        // ==========================================
        // JESTER
        // ==========================================

        [HarmonyPatch(typeof(JesterAI), "killPlayerAnimation")]
        public static class JesterPatch
        {
            [HarmonyPostfix]
            private static void Postfix(
                int playerId,
                ref IEnumerator __result)
            {
                if (__result == null)
                    return;

                __result = TrackMonsterAnimationDeath(
                    __result,
                    () => GetLocalPlayerById(playerId),
                    "Jester",
                    "death_dindon_de_la_farce"
                );
            }
        }



        // ==========================================
        // GHOST GIRL
        // ==========================================

        [HarmonyPatch(typeof(DressGirlAI), "OnCollideWithPlayer")]
        public static class GhostGirlPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                Collider other,
                out bool __state)
            {
                PlayerControllerB? player =
                    other?.GetComponent<PlayerControllerB>();

                __state =
                    player != null &&
                    player == LocalPlayer &&
                    !player.isPlayerDead;
            }

            [HarmonyPostfix]
            private static void Postfix(
                Collider other,
                bool __state)
            {
                PlayerControllerB? player =
                    other?.GetComponent<PlayerControllerB>();

                if (!__state || player == null || !player.isPlayerDead)
                    return;

                UnlockMonsterDeath(
                    "Ghost Girl",
                    "death_pedophobe"
                );
            }
        }



        // ==========================================
        // MANEATER
        // ==========================================

        [HarmonyPatch(typeof(CaveDwellerAI), "KillPlayerAnimationClientRpc")]
        public static class ManeaterPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                int playerObjectId,
                out bool __state)
            {
                PlayerControllerB? player =
                    GetLocalPlayerById(playerObjectId);

                __state =
                    player != null &&
                    !player.isPlayerDead;
            }

            [HarmonyPostfix]
            private static void Postfix(
                int playerObjectId,
                bool __state)
            {
                PlayerControllerB? player =
                    GetLocalPlayerById(playerObjectId);

                if (!__state || player == null || !player.isPlayerDead)
                    return;

                UnlockMonsterDeath(
                    "Maneater",
                    "death_pere_indigne"
                );
            }
        }


        // ==========================================
        // EARTH LEVIATHAN
        // ==========================================

        [HarmonyPatch(typeof(SandWormAI), "EatPlayer")]
        public static class EarthLeviathanPatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                PlayerControllerB playerScript,
                out bool __state)
            {
                __state =
                    playerScript != null &&
                    playerScript == LocalPlayer &&
                    !playerScript.isPlayerDead;
            }

            [HarmonyPostfix]
            private static void Postfix(
                PlayerControllerB playerScript,
                bool __state)
            {
                if (!__state || playerScript == null || !playerScript.isPlayerDead)
                    return;

                UnlockMonsterDeath(
                    "Earth Leviathan",
                    "death_appat"
                );
            }
        }


        // ==========================================
        // TULIP SNAKE
        // ==========================================

        [HarmonyPatch(typeof(FlowerSnakeEnemy), "StopClingingOnLocalClient")]
        public static class TulipSnakePatch
        {
            [HarmonyPrefix]
            private static void Prefix(FlowerSnakeEnemy __instance)
            {
                PlayerControllerB? player = __instance.clingingToPlayer;

                if (player == null || player != LocalPlayer)
                    return;

                if (!player.isPlayerDead)
                    return;

                if (player.causeOfDeath != CauseOfDeath.Gravity)
                    return;

                UnlockMonsterDeath(
                    "Tulip Snake",
                    "death_mauvais_atterissage"
                );
            }
        }


        // ==========================================
        // COMPANY MONSTER
        // ==========================================

        [HarmonyPatch(typeof(DepositItemsDesk), "AnimationGrabPlayer")]
        public static class CompanyMonsterPatch
        {
            [HarmonyPostfix]
            private static void Postfix(
                int playerID,
                ref IEnumerator __result)
            {
                if (__result == null)
                    return;

                __result = TrackMonsterAnimationDeath(
                    __result,
                    () => GetLocalPlayerById(playerID),
                    "Company Monster",
                    "death_si_proche_du_but"
                );
            }
        }


        // ==========================================
        // BACKWATER GUNKFISH
        // ==========================================

        [HarmonyPatch(typeof(StingrayAI), "SpitOnLocalPlayer")]
        public static class BackwaterGunkfishPatch
        {
            [HarmonyPostfix]
            private static void Postfix()
            {
                if (!IsLocalPlayerAlive())
                    return;

                UnlockMonsterDeath(
                    "Backwater Gunkfish",
                    "death_ramasseur_de_savonnette"
                );
            }
        }





    }
}
