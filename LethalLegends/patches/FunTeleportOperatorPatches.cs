using System.Collections;
using GameNetcodeStuff;
using HarmonyLib;
using LethalLegends.Tracking;
using UnityEngine;

namespace LethalLegends.Patches
{
    [HarmonyPatch(
        typeof(ShipTeleporter),
        "PressTeleportButtonOnLocalClient")]
    internal static class FunTeleportButtonPatch
    {
        private static void Prefix(
            ShipTeleporter __instance)
        {
            if (__instance.isInverseTeleporter ||
                !__instance.buttonTrigger.interactable)
                return;

            var player =
                GameNetworkManager.Instance?.localPlayerController;

            if (player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled)
                return;

            FunTeleportOperatorTracker.RecordButtonPress(
                __instance);
        }
    }

    [HarmonyPatch(typeof(ShipTeleporter), "beamUpPlayer")]
    internal static class FunTeleportBeamUpPatch
    {
        private static void Postfix(
            ShipTeleporter __instance,
            ref IEnumerator __result)
        {
            if (!FunTeleportOperatorTracker.ConsumeRequest(
                __instance))
                return;

            var target =
                StartOfRound.Instance?.mapScreen?.targetedPlayer;

            if (target == null ||
                !FunTeleportOperatorTracker.IsTeammate(target))
                return;

            __result = TrackTeleport(
                __result,
                __instance,
                target);
        }

        private static IEnumerator TrackTeleport(
     IEnumerator original,
     ShipTeleporter teleporter,
     PlayerControllerB target)
        {
            bool wasInDanger = false;
            bool bodyCouldBeTeleported = false;
            bool teleportStarted = false;
            bool hadStarted = false;

            try
            {
                while (true)
                {
                    if (hadStarted &&
                        target != null &&
                        target.shipTeleporterId == 1)
                    {
                        teleportStarted = true;

                        wasInDanger =
                            !target.isPlayerDead &&
                            FunTeleportOperatorTracker
                                .IsInDanger(target);

                        var body = target.deadBody;

                        bodyCouldBeTeleported =
                            body != null &&
                            (body.grabBodyObject == null ||
                             !body.grabBodyObject.isHeldByEnemy);
                    }

                    if (!original.MoveNext())
                        break;

                    hadStarted = true;

                    yield return original.Current;
                }

                if (!teleportStarted ||
                    target == null ||
                    teleporter == null ||
                    target.shipTeleporterId != -1)
                    yield break;

                if (target.deadBody != null)
                {
                    var round = StartOfRound.Instance;

                    if (round != null &&
                        bodyCouldBeTeleported &&
                        target.deadBody.transform.parent ==
                            round.elevatorTransform)
                    {
                        FunTeleportOperatorTracker
                            .RecordBodyTeleport();
                    }

                    yield break;
                }

                if (!target.isPlayerDead &&
                    target.isPlayerControlled &&
                    target.isInHangarShipRoom &&
                    target.isInElevator &&
                    !target.isInsideFactory &&
                    (target.transform.position -
                     teleporter.teleporterPosition.position)
                        .sqrMagnitude <= 4f)
                {
                    FunTeleportOperatorTracker
                        .RecordLivingTeleport(wasInDanger);
                }
            }
            finally
            {
                (original as System.IDisposable)?.Dispose();
            }
        }
    }
}