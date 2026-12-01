using System.Collections.Generic;
using GameNetcodeStuff;
using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class FunEquipmentTracker
    {
        private const int RequiredEquipmentTypes = 5;
        private static readonly Dictionary<PlayerControllerB, HashSet<Item>> PlayerEquipment = new();
        private static bool dayActive;
        public static void BeginDay(SelectableLevel level)
        {
            ResetDay();

            if (AchievementManager.IsUnlocked("fun_forces_speciales") &&
                AchievementManager.IsUnlocked("fun_gign"))
                return;

            if (level == null ||
                !level.planetHasTime ||
                !level.spawnEnemiesAndScrap ||
                StartOfRound.Instance == null)
                return;

            var localPlayer = GameNetworkManager.Instance?
                .localPlayerController;

            bool trackTeam =
                !AchievementManager.IsUnlocked("fun_gign");

            foreach (var player in StartOfRound.Instance.allPlayerScripts)
            {
                if (player == null ||
                    player.isPlayerDead ||
                    !player.isPlayerControlled)
                    continue;

                if (!trackTeam && player != localPlayer)
                    continue;

                PlayerEquipment[player] = new HashSet<Item>();
            }

            dayActive = PlayerEquipment.Count > 0;
        }

        public static void RecordUse(PlayerControllerB player, GrabbableObject item)
        {
            if (!dayActive ||
                player == null ||
                player.isPlayerDead ||
                !player.isPlayerControlled ||
                item == null ||
                item.itemProperties == null ||
                item.itemProperties.isScrap)
                return;

            if (!PlayerEquipment.TryGetValue(
                player, out var equipment))
                return;

            if (equipment.Count >= RequiredEquipmentTypes)
                return;

            equipment.Add(item.itemProperties);
        }

        private static bool HasQualified(PlayerControllerB player, HashSet<Item> equipment)
        {
            return player != null &&
                   !player.isPlayerDead &&
                   player.isPlayerControlled &&
                   player.isInHangarShipRoom &&
                   equipment.Count >= RequiredEquipmentTypes;
        }

        public static void CaptureDayResult()
        {
            if (!dayActive)
                return;

            var localPlayer = GameNetworkManager.Instance?
                .localPlayerController;

            if (localPlayer != null &&
                PlayerEquipment.TryGetValue(
                    localPlayer, out var localEquipment) &&
                HasQualified(localPlayer, localEquipment))
            {
                AchievementManager.Unlock("fun_forces_speciales");

                if (!AchievementManager.IsUnlocked("fun_gign") &&
                    PlayerEquipment.Count >= 2 &&
                    HasTeamQualified())
                {
                    AchievementManager.Unlock("fun_gign");
                }
            }

            ResetDay();
        }

        private static bool HasTeamQualified()
        {
            var round = StartOfRound.Instance;

            if (round == null)
                return false;

            int qualifiedPlayers = 0;

            foreach (var entry in PlayerEquipment)
            {
                if (!HasQualified(entry.Key, entry.Value))
                    return false;

                qualifiedPlayers++;
            }

            foreach (var player in round.allPlayerScripts)
            {
                if (player == null ||
                    !player.isPlayerControlled)
                    continue;

                if (!PlayerEquipment.ContainsKey(player))
                    return false;
            }

            return qualifiedPlayers >= 2;
        }
        public static void ResetDay()
        {
            dayActive = false;
            PlayerEquipment.Clear();
        }
    }
}