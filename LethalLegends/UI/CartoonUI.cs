using System.Collections.Generic;
using UnityEngine;

namespace LethalLegends.UI
{
    public static class CartoonUI
    {
        private static readonly Dictionary<(int, int, int), Texture2D> cache = new();

        // ============================================================
        // ROUNDED TEXTURE GENERATION
        // ============================================================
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

                    float alpha = radius == 0
                        ? 1f
                        : Mathf.Clamp01(radius - distance + 0.5f);

                    Color pixelColor = color;
                    pixelColor.a *= alpha;

                    pixels[y * width + x] = pixelColor;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            return texture;
        }

        // ============================================================
        // ROUNDED BORDERS
        // ============================================================
        public static void DrawRoundedBorder(
            Rect rect,
            Color background,
            Color borderColor,
            int radius = 16,
            int thickness = 2)
        {
            DrawRoundedRect(rect, borderColor, radius);

            Rect inner = new Rect(
                rect.x + thickness,
                rect.y + thickness,
                rect.width - thickness * 2,
                rect.height - thickness * 2
            );

            DrawRoundedRect(
                inner,
                background,
                Mathf.Max(0, radius - thickness)
            );
        }

        // ============================================================
        // ROUNDED RECTANGLES
        // ============================================================
        public static void DrawRoundedRect(
            Rect rect,
            Color color,
            int radius = 16)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (rect.width <= 0f || rect.height <= 0f)
                return;

            int width = Mathf.Max(1, Mathf.CeilToInt(rect.width));
            int height = Mathf.Max(1, Mathf.CeilToInt(rect.height));

            Texture2D texture = GetCachedTexture(
                width,
                height,
                radius
            );

            Color previousColor = GUI.color;

            try
            {
                GUI.color = previousColor * color;
                GUI.DrawTexture(rect, texture);
            }
            finally
            {
                GUI.color = previousColor;
            }
        }

        // ============================================================
        // SHARED TEXTURE CACHE
        // ============================================================
        private static Texture2D GetCachedTexture(
            int width,
            int height,
            int radius)
        {
            radius = Mathf.Clamp(
                radius,
                0,
                Mathf.Min(width, height) / 2
            );

            var key = (width, height, radius);

            if (!cache.TryGetValue(key, out Texture2D texture)
                || texture == null)
            {
                texture = CreateRoundedTexture(
                    width,
                    height,
                    radius,
                    Color.white
                );

                cache[key] = texture;
            }

            return texture;
        }
    }
}