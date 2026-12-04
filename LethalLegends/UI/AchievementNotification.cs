using LethalLegends.Localization;
using UnityEngine;
using LethalLegends.Achievements;

namespace LethalLegends.UI
{
    public static class AchievementNotification
    {
        private static bool soundPlayed;
        private static readonly Queue<AchievementDefinition> queue = new();
        private static AchievementDefinition? currentAchievement;
        private static float startedAt;
        private static GUIStyle? headingStyle, nameStyle, descriptionStyle, titleStyle, fallbackStyle;
        private static Texture2D? frameMask;
        private static readonly Color IconBackground = new Color(0.12f, 0.15f, 0.21f, 0.96f);

        // ============================================================
        // NOTIFICATION QUEUE
        // ============================================================
        public static void Show(AchievementDefinition achievement)
        {
            queue.Enqueue(achievement);
        }

        private static float Duration(AchievementRarity rarity) => rarity switch
        {
            AchievementRarity.Easy => 3.5f,
            AchievementRarity.Medium => 4f,
            AchievementRarity.Hard => 4.5f,
            AchievementRarity.Impossible => 5f,
            AchievementRarity.Ultimate => 6.5f,
            _ => 4f
        };

        private static int ParticleCount(AchievementRarity rarity) => rarity switch
        {
            AchievementRarity.Medium => 12,
            AchievementRarity.Hard => 24,
            AchievementRarity.Impossible => 64,
            AchievementRarity.Ultimate => 120,
            _ => 0
        };

        private static bool IsRainbow(AchievementRarity rarity) =>
            rarity == AchievementRarity.Ultimate;

        // ============================================================
        // STYLES AND REUSABLE TEXTURES
        // ============================================================
        private static GUIStyle MakeStyle(int size, bool bold)
        {
            return new GUIStyle(GUI.skin.label)
            {
                fontSize = size,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
        }

        private static void InitializeStyles()
        {
            headingStyle ??= MakeStyle(15, true);
            nameStyle ??= MakeStyle(27, true);
            descriptionStyle ??= MakeStyle(17, false);
            titleStyle ??= MakeStyle(15, true);
            fallbackStyle ??= MakeStyle(48, true);
            // Fixed-size texture: avoid filling CartoonUI's cache during animation.
            if (frameMask == null)
                frameMask = CartoonUI.CreateRoundedTexture(128, 128, 20, Color.white);
        }

        // ============================================================
        // ANIMATION TIMELINE
        // ============================================================
        public static void Draw()
        {
            if (Event.current.type != EventType.Repaint) return;
            float now = Time.realtimeSinceStartup;
            if (currentAchievement != null && now - startedAt >= Duration(currentAchievement.Rarity))
                currentAchievement = null;
            if (currentAchievement == null)
            {
                if (queue.Count == 0) return;
                currentAchievement = queue.Dequeue();
                startedAt = now;
                soundPlayed = false;
            }

            InitializeStyles();
            AchievementDefinition achievement = currentAchievement;
            float elapsed = now - startedAt;
            // ============================================================
            // ACHIEVEMENT SOUND REVEAL
            // ============================================================

            if (!soundPlayed && elapsed >= 0.35f)
            {
                soundPlayed = true;
                AchievementSounds.Play(achievement.Rarity);
            }
            float duration = Duration(achievement.Rarity);
            float alpha = Smooth(elapsed / 0.22f) * Smooth((duration - elapsed) / 0.55f);
            float reveal = Smooth((elapsed - 0.35f) / 0.4f);
            float textAlpha = alpha * Smooth((elapsed - 0.85f) / 0.4f);
            float zoom = Mathf.Lerp(0.72f, 1f, Smooth(elapsed / 0.35f));
            float scale = Mathf.Min(Screen.width / 1440f, Screen.height / 810f);
            if (scale <= 0f) return;
            Color rarityColor = achievement.Rarity == AchievementRarity.Easy
                ? Color.white : AchievementRarityUI.GetColor(achievement.Rarity);
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            int previousDepth = GUI.depth;
            try
            {
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
                GUI.depth = -100;
                float cx = Screen.width / scale * 0.5f;
                float cy = Screen.height / scale * 0.25f;
                float size = 108f * zoom;
                Rect frame = new Rect(cx - size / 2f, cy - size / 2f, size, size);
                DrawParticles(frame.center, achievement.Rarity, rarityColor, elapsed, alpha * reveal);
                DrawFrame(frame, achievement.Rarity, rarityColor, elapsed, alpha, reveal);
                Texture2D? icon = AchievementIcons.Get(achievement.Id);
                GUI.color = new Color(1f, 1f, 1f, alpha);
                if (icon != null)
                    GUI.DrawTexture(Inset(frame, 9f), icon, ScaleMode.ScaleToFit);
                else
                    DrawLabel(frame, "★", fallbackStyle!, Color.white, alpha);

                if (textAlpha > 0f)
                {
                    float y = cy + 59f + (1f - Smooth((elapsed - 0.85f) / 0.4f)) * 8f;
                    float width = Mathf.Min(520f, Screen.width / scale - 24f);
                    float x = cx - width / 2f;
                    DrawLabel(
                        new Rect(x, y, width, 23f),
                        LocalizationManager.Translate(
                            "SUCCÈS DÉBLOQUÉ !",
                            "ACHIEVEMENT UNLOCKED!"),
                        headingStyle!, rarityColor, textAlpha);

                    DrawLabel(
                        new Rect(x, y + 23f, width, 37f),
                        achievement.LocalizedName,
                        nameStyle!, Color.white, textAlpha);

                    DrawLabel(
                        new Rect(x, y + 60f, width, 44f),
                        achievement.LocalizedDescription,
                        descriptionStyle!, Color.white, textAlpha);

                    DrawLabel(
                        new Rect(x, y + 104f, width, 25f),
                        LocalizationManager.Translate("Titre : ", "Title: ")
                            + achievement.LocalizedTitle,
                        titleStyle!, rarityColor, textAlpha);
                }
            }
            finally
            {
                GUI.matrix = previousMatrix;
                GUI.color = previousColor;
                GUI.depth = previousDepth;
            }
        }

        // ============================================================
        // RARITY FRAME
        // ============================================================
        private static void DrawFrame(Rect rect, AchievementRarity rarity, Color color, float elapsed, float alpha, float reveal)
        {
            bool rainbow = IsRainbow(rarity);
            bool glow = rarity != AchievementRarity.Easy && rarity != AchievementRarity.Medium;
            float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * 5f);
            if (glow)
            {
                for (int i = 3; i >= 1; i--)
                {
                    Color tint = rainbow ? Color.HSVToRGB(Mathf.Repeat(elapsed * 0.45f + i * 0.12f, 1f), 0.8f, 1f) : color;
                    DrawMask(Inset(rect, -i * 3f), tint, alpha * reveal * (0.07f + pulse * 0.06f));
                }
            }
            Color border = rainbow ? Color.HSVToRGB(Mathf.Repeat(elapsed * 0.55f, 1f), 0.8f, 1f) : color;
            DrawMask(rect, border, alpha);
            DrawMask(Inset(rect, rainbow ? 4f : 3f), IconBackground, alpha);
        }

        private static void DrawMask(Rect rect, Color color, float alpha)
        {
            GUI.color = new Color(color.r, color.g, color.b, color.a * alpha);
            GUI.DrawTexture(rect, frameMask!);
        }

        // ============================================================
        // PARTICLES
        // ============================================================
        private static void DrawParticles(Vector2 center, AchievementRarity rarity, Color color, float elapsed, float alpha)
        {
            int count = ParticleCount(rarity);
            if (count == 0 || alpha <= 0f) return;
            bool rainbow = IsRainbow(rarity);
            for (int i = 0; i < count; i++)
            {
                float life = Mathf.Repeat(elapsed * (0.55f + (i % 5) * 0.08f) + i * 0.618f, 1f);
                float angle = i * 2.399963f + elapsed * 0.3f;
                float distance = Mathf.Lerp(54f, rainbow ? 105f : 80f, life);
                float x = center.x + Mathf.Cos(angle) * distance;
                float y = center.y + Mathf.Sin(angle) * distance;
                float size = (2f + i % 4) * (1f - life * 0.6f);
                Color tint = color;
                GUI.color = new Color(tint.r, tint.g, tint.b, alpha * Mathf.Sin(life * Mathf.PI));
                GUI.DrawTexture(new Rect(x - size / 2f, y - size / 2f, size, size), Texture2D.whiteTexture);
            }
        }

        // ============================================================
        // SHARED HELPERS
        // ============================================================
        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        private static Rect Inset(Rect rect, float amount) => new Rect(rect.x + amount, rect.y + amount, rect.width - amount * 2f, rect.height - amount * 2f);

        private static void DrawLabel(Rect rect, string text, GUIStyle style, Color color, float alpha)
        {
            GUI.color = new Color(1f, 1f, 1f, alpha);
            style.normal.textColor = Color.black;
            GUI.Label(new Rect(rect.x + 1f, rect.y + 2f, rect.width, rect.height), text, style);
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
        }
    }
}
