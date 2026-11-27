using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using LethalLegends.Network;

namespace LethalLegends.Patches
{
    public static class EnemyAttackPatches
    {
        [HarmonyPatch(typeof(HoarderBugAI),
            nameof(HoarderBugAI.OnCollideWithPlayer))]
        private static class HoarderBugAttackPatch
        {
            private static void Prefix(
                Collider other,
                out (PlayerControllerB? player,
                     int health,
                     bool wasDead) __state)
            {
                __state = default;

                var player = GameNetworkManager.Instance
                    ?.localPlayerController;

                if (player == null || player.isPlayerDead)
                    return;

                if (other.gameObject != player.gameObject)
                    return;

                __state = (
                    player,
                    player.health,
                    player.isPlayerDead
                );
            }

            private static void Postfix(
                HoarderBugAI __instance,
                (PlayerControllerB? player,
                 int health,
                 bool wasDead) __state)
            {
                var player = __state.player;

                if (player == null || __state.wasDead)
                    return;

                bool killed = player.isPlayerDead;
                bool damaged = player.health < __state.health;

                if (!damaged && !killed)
                    return;

                EnemyCombatNetworkSync.ReportAttack(__instance, killed);

                LethalLegendsPlugin.Log.LogInfo(
                    $"[ENEMY ATTACK] " +
                    $"Enemy={__instance.NetworkObjectId} | " +
                    $"Victim={player.playerUsername} | " +
                    $"Damage={__state.health - player.health} | " +
                    $"Killed={killed}");
            }
        }
    }
}