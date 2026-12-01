using System;
using HarmonyLib;
using LethalLegends.Tracking;

namespace LethalLegends.Patches
{
    [HarmonyPatch(typeof(NoisemakerProp), "ItemActivate")]
    internal static class FunNoiseMakerPatch
    {
        private static void Prefix(
            NoisemakerProp __instance,
            bool buttonDown,
            out bool __state)
        {
            __state = false;

            if (!buttonDown || !__instance.IsOwner)
                return;

            var localPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            if (localPlayer == null ||
                localPlayer.isPlayerDead ||
                !localPlayer.isPlayerControlled ||
                __instance.playerHeldBy != localPlayer)
                return;

            __state = true;

            FunNoiseTracker.BeginNoise();
        }

        private static void Postfix(bool __state)
        {
            if (!__state)
                return;

            FunNoiseTracker.EndNoise();
            FunNoiseTracker.RecordNoiseMakerUse();
        }

        private static Exception? Finalizer(
            Exception? __exception,
            bool __state)
        {
            if (__state)
                FunNoiseTracker.EndNoise();

            return __exception;
        }
    }

    [HarmonyPatch(
        typeof(MouthDogAI),
        "EnrageDogOnLocalClient")]
    internal static class FunNoiseDogReactionPatch
    {
        private static void Postfix(MouthDogAI __instance)
        {
            if (!FunNoiseTracker.IsLocalNoiseActive)
                return;

            if (__instance.isEnemyDead)
                return;

            FunNoiseTracker.RecordDogReaction();
        }
    }
}