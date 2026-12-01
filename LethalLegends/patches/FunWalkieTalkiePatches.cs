using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(WalkieTalkie), "SetLocalClientSpeaking")]
    internal static class FunWalkieTalkiePatch
    {
        private const float RequiredDistanceSquared = 900f;

        private static void Prefix(
            WalkieTalkie __instance,
            bool speaking,
            PlayerControllerB ___previousPlayerHeldBy,
            out bool __state)
        {
            __state = false;

            if (!speaking ||
                !__instance.IsOwner ||
                !__instance.isBeingUsed ||
                AchievementManager.IsUnlocked("fun_action_man"))
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            __state =
                player != null &&
                !player.isPlayerDead &&
                player.isPlayerControlled &&
                __instance.playerHeldBy == player &&
                ___previousPlayerHeldBy == player &&
                !player.speakingToWalkieTalkie;
        }

        private static void Postfix(
            WalkieTalkie __instance,
            bool __state)
        {
            if (!__state)
                return;

            var player = GameNetworkManager.Instance?
                .localPlayerController;

            if (player == null ||
                !player.speakingToWalkieTalkie)
                return;

            Vector3 position = player.transform.position;

            foreach (var walkie in WalkieTalkie.allWalkieTalkies)
            {
                if (walkie == null ||
                    walkie == __instance ||
                    !walkie.isBeingUsed ||
                    !walkie.isHeld)
                    continue;

                var teammate = walkie.playerHeldBy;

                if (teammate == null ||
                    teammate == player ||
                    teammate.isPlayerDead ||
                    !teammate.isPlayerControlled ||
                    !teammate.holdingWalkieTalkie)
                    continue;

                if ((teammate.transform.position - position)
                    .sqrMagnitude <= RequiredDistanceSquared)
                    continue;

                AchievementManager.Unlock("fun_action_man");
                return;
            }
        }
    }
}