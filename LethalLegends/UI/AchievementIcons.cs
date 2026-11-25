
using System.Collections.Generic;
using UnityEngine;

namespace LethalLegends.UI
{
    public static class AchievementIcons
    {
        private static readonly Dictionary<string, Texture2D> icons = new();

        // Charge les illustrations depuis le dossier du mod
        public static void Initialize(string pluginDirectory)
        {
            foreach (Texture2D texture in icons.Values)
            {
                UnityEngine.Object.Destroy(texture);
            }

            icons.Clear();

            string iconsDirectory = System.IO.Path.Combine(
                pluginDirectory,
                "LethalLegends",
                "Icons"
            );

            if (!System.IO.Directory.Exists(iconsDirectory))
            {
                System.IO.Directory.CreateDirectory(iconsDirectory);
            }

            foreach (string file in System.IO.Directory.GetFiles(
                iconsDirectory,
                "*.png"
            ))
            {
                string id = System.IO.Path.GetFileNameWithoutExtension(file);

                byte[] bytes = System.IO.File.ReadAllBytes(file);

                Texture2D texture = new Texture2D(2, 2);

                if (ImageConversion.LoadImage(texture, bytes, true))
                {
                    texture.filterMode = FilterMode.Bilinear;
                    icons[id] = texture;
                }
                else
                {
                    UnityEngine.Object.Destroy(texture);
                }
            }

            LethalLegendsPlugin.Log.LogInfo(
                $"{icons.Count} icônes de succès chargées."
            );
        }

        public static Texture2D? Get(string achievementId)
        {
            return icons.TryGetValue(achievementId, out Texture2D texture)
                ? texture
                : null;
        }
    }
}
