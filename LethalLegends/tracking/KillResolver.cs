using System.Collections.Generic;
using GameNetcodeStuff;

namespace LethalLegends.Tracking
{
    public static class KillResolver
    {
        // ============================================================
        // ACTIVE HIT CONTEXT
        // ============================================================

        private sealed class HitContext
        {
            public PlayerControllerB Attacker { get; }
            public string WeaponId { get; }

            public bool WasStunned { get; }

            public HitContext(
                PlayerControllerB attacker,
                string weaponId,
                bool wasStunned)
            {
                Attacker = attacker;
                WeaponId = weaponId;
                WasStunned = wasStunned;
            }
        }

        private static readonly Dictionary<EnemyAI, HitContext> ActiveHits = new();
        private static readonly Dictionary<EnemyAI, HitContext> LastHits = new();

        // ============================================================
        // WEAPON CONTEXT
        // Temporary context for shotgun shots and egg explosions
        // ============================================================

        private static PlayerControllerB? currentWeaponAttacker;
        private static string currentWeaponId = string.Empty;

        public static (PlayerControllerB? attacker, string weaponId)
            BeginWeaponContext(
                PlayerControllerB? attacker,
                string weaponId)
        {
            var previous = (
                currentWeaponAttacker,
                currentWeaponId
            );

            currentWeaponAttacker = attacker;
            currentWeaponId = weaponId;

            return previous;
        }

        public static void EndWeaponContext(
            (PlayerControllerB? attacker, string weaponId) previous)
        {
            currentWeaponAttacker = previous.attacker;
            currentWeaponId = previous.weaponId;
        }

        // ============================================================
        // HIT REGISTRATION
        // ============================================================

        public static bool BeginHit(
            EnemyAI enemy,
            PlayerControllerB? attacker,
            int hitID)
        {
            if (enemy == null || enemy.isEnemyDead)
                return false;

            if (ActiveHits.ContainsKey(enemy))
                return false;

            if (attacker == null &&
                (currentWeaponId == "easter_egg" ||
                 currentWeaponId == "landmine"))
            {
                attacker = currentWeaponAttacker;
            }

            if (attacker == null)
            {
                LastHits.Remove(enemy);
                return false;
            }

            var context = new HitContext(
                attacker,
                ResolveWeapon(attacker, hitID),
                enemy.stunNormalizedTimer > 0f
            );

            ActiveHits[enemy] = context;
            LastHits[enemy] = context;

            if (attacker == GameNetworkManager.Instance?.localPlayerController)
            {
                KillTracker.RecordNutcrackerHit(enemy);
            }

            return true;
        }

        public static void EndHit(EnemyAI enemy)
        {
            ActiveHits.Remove(enemy);
        }

        // ============================================================
        // KILL RESOLUTION
        // ============================================================

        public static void ConfirmKill(EnemyAI enemy)
        {
            if (enemy == null || !enemy.isEnemyDead)
                return;

            if (!LastHits.TryGetValue(enemy, out var context))
                return;

            // Consume the context to prevent duplicate kill registration.
            LastHits.Remove(enemy);
            ActiveHits.Remove(enemy);

            var localPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            if (localPlayer == null ||
                context.Attacker != localPlayer)
                return;

            string enemyId = enemy.GetType().Name;

            KillTracker.RecordKill(enemyId, context.WeaponId);
            KillTracker.CheckNutcrackerKill(enemy);
            EnemyCombatTracker.ConfirmKill(enemy);

            if (context.WasStunned)
            {
                KillTracker.RecordStunnedEnemyKill();
            }
        }

        public static void ResetRound()
        {
            ActiveHits.Clear();
            LastHits.Clear();

            currentWeaponAttacker = null;
            currentWeaponId = string.Empty;
        }

        // ============================================================
        // WEAPON IDENTIFICATION
        // ============================================================

        private static string ResolveWeapon(
            PlayerControllerB attacker,
            int hitID)
        {
            // Explicit weapon context takes priority.
            if (currentWeaponAttacker == attacker &&
                !string.IsNullOrEmpty(currentWeaponId))
            {
                return currentWeaponId;
            }

            string? itemName = attacker
                .currentlyHeldObjectServer?
                .itemProperties?
                .itemName;

            // Shovel and stop sign share the same hit ID.
            if (hitID == 1)
            {
                return itemName switch
                {
                    "Shovel" => "shovel",
                    "Stop sign" => "stop_sign",
                    _ => string.Empty
                };
            }

            // Knife
            if (hitID == 5)
                return "knife";

            return string.Empty;
        }
    }
}