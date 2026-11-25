
using System.Collections.Generic;
using UnityEngine;
using LethalLegends.Achievements;

namespace LethalLegends.UI
{
    public static class AchievementNotification
    {
        private static readonly Queue<AchievementDefinition> queue = new();

        private static AchievementDefinition? currentAchievement;
        private static float hideAt;

        private const float Duration = 5f;

        private static readonly Color Background =
            new Color(0.09f, 0.11f, 0.16f, 0.98f);

        private static readonly Color IconBackground =
            new Color(0.22f, 0.27f, 0.36f);

        private static readonly Color Gold =
            new Color(0.97f, 0.78f, 0.41f);

        private static readonly Color Muted =
            new Color(0.70f, 0.75f, 0.84f);

        private static GUIStyle? headingStyle;
        private static GUIStyle? nameStyle;
        private static GUIStyle? descriptionStyle;

        public static void Show(AchievementDefinition achievement)
        {
            queue.Enqueue(achievement);
        }

        private static void InitializeStyles()
        {
            headingStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Gold }
            };

            nameStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                normal = { textColor = Color.white }
            };

            descriptionStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = Muted }
            };
        }

        public static void Draw()
        {
            if (currentAchievement == null)
            {
                if (queue.Count == 0)
                    return;

                currentAchievement = queue.Dequeue();
                hideAt = Time.realtimeSinceStartup + Duration;
            }

            if (Time.realtimeSinceStartup >= hideAt)
            {
                currentAchievement = null;
                return;
            }

            InitializeStyles();

            float width = Mathf.Min(370f, Screen.width - 30f);
            float height = 115f;

            Rect notification = new Rect(
                Screen.width - width - 15f,
                20f,
                width,
                height
            );

            CartoonUI.DrawRoundedRect(
                notification,
                Background,
                18
            );

            Rect iconRect = new Rect(
                notification.x + 14,
                notification.y + 25,
                62,
                62
            );

            CartoonUI.DrawRoundedRect(
                iconRect,
                IconBackground,
                14
            );

            Texture2D? icon = AchievementIcons.Get(
                currentAchievement.Id
            );

            if (icon != null)
            {
                GUI.DrawTexture(
                    new Rect(
                        iconRect.x + 8,
                        iconRect.y + 8,
                        iconRect.width - 16,
                        iconRect.height - 16
                    ),
                    icon,
                    ScaleMode.ScaleToFit
                );
            }
            else
            {
                GUI.Label(iconRect, "★");
            }

            float textX = notification.x + 88;
            float textWidth = width - 102;

            GUI.Label(
                new Rect(textX, notification.y + 14, textWidth, 20),
                "SUCCÈS DÉBLOQUÉ !",
                headingStyle!
            );

            GUI.Label(
                new Rect(textX, notification.y + 38, textWidth, 42),
                currentAchievement.Name,
                nameStyle!
            );

            GUI.Label(
                new Rect(textX, notification.y + 83, textWidth, 20),
                "Titre : " + currentAchievement.Title,
                descriptionStyle!
            );

            // Barre de durée restante
            float remaining = Mathf.Clamp01(
                (hideAt - Time.realtimeSinceStartup) / Duration
            );

            Rect progressBackground = new Rect(
                notification.x + 14,
                notification.yMax - 9,
                width - 28,
                4
            );

            CartoonUI.DrawRoundedRect(
                progressBackground,
                IconBackground,
                2
            );

            if (remaining > 0f)
            {
                CartoonUI.DrawRoundedRect(
                    new Rect(
                        progressBackground.x,
                        progressBackground.y,
                        progressBackground.width * remaining,
                        progressBackground.height
                    ),
                    Gold,
                    2
                );
            }
        }
    }
}
