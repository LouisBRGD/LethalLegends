
using System.Collections.Generic;
using UnityEngine;

namespace LethalLegends.Titles
{
    public static class TitleNetworkManager
    {
        // Associe chaque joueur du lobby à son titre équipé.
        private static readonly Dictionary<ulong, string> PlayerTitles = new();

        // Enregistre ou met à jour le titre d'un joueur.
        public static void SetPlayerTitle(ulong playerId, string title)
        {
            PlayerTitles[playerId] = title ?? "";

            LethalLegendsPlugin.Log.LogInfo(
                $"Titre enregistré pour le joueur {playerId} : {title}"
            );
        }

        // Récupère le titre d'un joueur.
        public static string GetPlayerTitle(ulong playerId)
        {
            return PlayerTitles.TryGetValue(playerId, out string? title)
                ? title
                : "";
        }

        // Supprime les informations d'un joueur déconnecté.
        public static void RemovePlayer(ulong playerId)
        {
            PlayerTitles.Remove(playerId);
        }

        // Réinitialise les titres lors d'un changement de lobby.
        public static void Clear()
        {
            PlayerTitles.Clear();

            LethalLegendsPlugin.Log.LogInfo(
                "Titres multijoueurs réinitialisés."
            );
        }

        // Enregistre le titre actuellement équipé par le joueur local.
        public static void SetLocalTitle(ulong playerId)
        {
            string title = TitleManager.GetSelectedTitle();

            SetPlayerTitle(playerId, title);
        }

        public static Dictionary<ulong, string> GetAllPlayerTitles()
        {
            return new Dictionary<ulong, string>(PlayerTitles);
        }
    }
}
