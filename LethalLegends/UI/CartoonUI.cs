
using System;
using UnityEngine;

namespace LethalLegends.UI
{
    public static class CartoonUI
    {
        // Crée une texture avec des coins arrondis
        public static Texture2D CreateRoundedTexture(
            int width,
            int height,
            int radius,
            Color color)
        {
            Texture2D texture = new Texture2D(
                width,
                height,
                TextureFormat.RGBA32,
                false
            );

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            radius = Mathf.Clamp(
                radius,
                0,
                Mathf.Min(width, height) / 2
            );

            Color32[] pixels = new Color32[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float closestX = Mathf.Clamp(
                        x + 0.5f,
                        radius,
                        width - radius
                    );

                    float closestY = Mathf.Clamp(
                        y + 0.5f,
                        radius,
                        height - radius
                    );

                    float dx = x + 0.5f - closestX;
                    float dy = y + 0.5f - closestY;

                    float distance = Mathf.Sqrt(
                        dx * dx + dy * dy
                    );

                    float alpha = Mathf.Clamp01(
                        radius - distance + 0.5f
                    );

                    Color pixelColor = color;
                    pixelColor.a *= alpha;

                    pixels[y * width + x] = pixelColor;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            return texture;
        }

        // Dessine un rectangle arrondi
        public static void DrawRoundedRect(
            Rect rect,
            Color color,
            int radius = 16)
        {
            int width = Mathf.Max(1, Mathf.CeilToInt(rect.width));
            int height = Mathf.Max(1, Mathf.CeilToInt(rect.height));

            Texture2D texture = GetCachedTexture(
                width,
                height,
                radius,
                color
            );

            GUI.DrawTexture(rect, texture);
        }

        // Cache les textures pour éviter de les recréer
        // à chaque frame
        private static readonly System.Collections.Generic
            .Dictionary<string, Texture2D> cache = new();

        private static Texture2D GetCachedTexture(
            int width,
            int height,
            int radius,
            Color color)
        {
            string key =
                $"{width}_{height}_{radius}_{ColorUtility.ToHtmlStringRGBA(color)}";

            if (!cache.TryGetValue(key, out Texture2D texture)
                || texture == null)
            {
                texture = CreateRoundedTexture(
                    width,
                    height,
                    radius,
                    color
                );

                cache[key] = texture;
            }

            return texture;
        }
    }
}
