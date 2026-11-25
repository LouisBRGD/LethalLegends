using System;
using System.Linq;
using UnityEngine;
using LethalLegends.Achievements;
using LethalLegends.Titles;

namespace LethalLegends.UI
{
    public static class AchievementMenu
    {
        private static Vector2 scrollPosition = Vector2.zero;
        private static int selectedTab = 0;
        private static int selectedFilter = 0;
        private static int selectedCategory = 0;

        public static Action? OnClose;

        private static readonly string[] CategoryLabels =
        {
            "TOUTES", "MORTS", "KILLS", "EXPLORATION",
            "SCRAP & ÉCONOMIE", "FUN & SECRETS", "DÉFIS LÉGENDAIRES"
        };

        private static readonly AchievementCategory[] Categories =
        {
            AchievementCategory.Deaths,
            AchievementCategory.Kills,
            AchievementCategory.Exploration,
            AchievementCategory.ScrapEconomy,
            AchievementCategory.FunSecrets,
            AchievementCategory.LegendaryChallenges
        };

        private static readonly Color Background = new Color(0.09f, 0.11f, 0.16f, 1f);
        private static readonly Color Sidebar = new Color(0.12f, 0.15f, 0.21f, 1f);
        private static readonly Color CardBackground = new Color(0.16f, 0.20f, 0.28f, 1f);
        private static readonly Color Gold = new Color(0.97f, 0.78f, 0.41f);
        private static readonly Color Muted = new Color(0.70f, 0.75f, 0.84f);
        private static readonly Color Green = new Color(0.53f, 0.85f, 0.64f);
        private static readonly Color ButtonBackground = new Color(0.22f, 0.27f, 0.36f);

        private static GUIStyle? titleStyle;
        private static GUIStyle? headingStyle;
        private static GUIStyle? textStyle;
        private static GUIStyle? mutedStyle;
        private static GUIStyle? goldStyle;
        private static GUIStyle? buttonStyle;
        private static GUIStyle? iconStyle;
        private static GUIStyle? statusStyle;

        private static void InitializeStyles()
        {
            titleStyle ??= MakeStyle(30, Gold, true);
            headingStyle ??= MakeStyle(21, Color.white, true);
            textStyle ??= MakeStyle(17, Color.white, true);
            mutedStyle ??= MakeStyle(14, Muted, false, true);
            goldStyle ??= MakeStyle(15, Gold);
            buttonStyle ??= MakeStyle(15, Color.white, true, false, TextAnchor.MiddleCenter);
            iconStyle ??= MakeStyle(30, Gold, false, false, TextAnchor.MiddleCenter);
            statusStyle ??= MakeStyle(13, Green, true, false, TextAnchor.MiddleCenter);
        }

        private static GUIStyle MakeStyle(int size, Color color, bool bold = false,
            bool wrap = false, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = size;
            style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            style.wordWrap = wrap;
            style.alignment = alignment;
            style.normal.textColor = color;
            return style;
        }

        private static bool RoundedButton(Rect rect, string label, bool selected = false)
        {
            CartoonUI.DrawRoundedRect(rect, selected ? Gold : ButtonBackground, 12);
            Color previous = buttonStyle!.normal.textColor;
            buttonStyle.normal.textColor = selected ? Background : Color.white;
            GUI.Label(rect, label, buttonStyle);
            buttonStyle.normal.textColor = previous;
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        public static void Draw()
        {
            InitializeStyles();

            // Virtual canvas: keeps proportions consistent across resolutions.
            const float baseWidth = 1440f;
            const float baseHeight = 810f;
            float scale = Mathf.Min(Screen.width / baseWidth, Screen.height / baseHeight);
            if (scale <= 0f) return;
            float viewWidth = Screen.width / scale;
            float viewHeight = Screen.height / scale;

            Matrix4x4 previousMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            try
            {
                CartoonUI.DrawRoundedRect(new Rect(0f, 0f, viewWidth, viewHeight), Background, 0);

                float margin = 32f;
                float headerBottom = 156f;
                GUI.Label(new Rect(margin, 22f, 500f, 48f), "LETHAL LEGENDS", titleStyle!);
                GUI.Label(new Rect(margin, 69f, 600f, 24f), "TA COLLECTION DE SUCCÈS", mutedStyle!);

                if (RoundedButton(new Rect(viewWidth - 76f, 30f, 44f, 42f), "X"))
                {
                    OnClose?.Invoke();
                    return;
                }

                float tabY = 103f;
                if (RoundedButton(new Rect(margin, tabY, 205f, 43f), "SUCCÈS", selectedTab == 0))
                {
                    selectedTab = 0;
                    scrollPosition = Vector2.zero;
                }
                if (RoundedButton(new Rect(margin + 219f, tabY, 205f, 43f), "TITRES", selectedTab == 1))
                {
                    selectedTab = 1;
                    scrollPosition = Vector2.zero;
                }

                float contentBottom = viewHeight - 28f;
                float contentHeight = Mathf.Max(150f, contentBottom - headerBottom);
                float sidebarWidth = Mathf.Clamp(viewWidth * 0.225f, 260f, 345f);
                float mainX = margin + sidebarWidth + 20f;
                float mainWidth = Mathf.Max(350f, viewWidth - mainX - margin);

                if (selectedTab == 0)
                {
                    DrawSidebar(new Rect(margin, headerBottom, sidebarWidth, contentHeight));
                    DrawAchievements(new Rect(mainX, headerBottom, mainWidth, contentHeight));
                }
                else
                {
                    DrawTitles(new Rect(margin, headerBottom,
                        viewWidth - 2f * margin, contentHeight));
                }
            }
            finally
            {
                GUI.matrix = previousMatrix;
            }
        }

        private static void DrawSidebar(Rect area)
        {
            CartoonUI.DrawRoundedRect(area, Sidebar, 20);
            GUI.Label(new Rect(area.x + 22f, area.y + 20f, area.width - 44f, 35f),
                "CATÉGORIES", headingStyle!);

            for (int i = 0; i < CategoryLabels.Length; i++)
            {
                Rect button = new Rect(area.x + 16f, area.y + 75f + i * 58f,
                    area.width - 32f, 45f);
                if (RoundedButton(button, CategoryLabels[i], selectedCategory == i))
                {
                    selectedCategory = i;
                    scrollPosition = Vector2.zero;
                }
            }
        }

        private static void DrawAchievements(Rect area)
        {
            var all = AchievementManager.GetAll().ToList();
            int total = all.Count;
            int unlocked = all.Count(a => AchievementManager.IsUnlocked(a.Id));

            CartoonUI.DrawRoundedRect(new Rect(area.x, area.y, area.width, 125f), Sidebar, 18);
            GUI.Label(new Rect(area.x + 22f, area.y + 13f, area.width - 44f, 34f),
                "PROGRESSION", headingStyle!);
            GUI.Label(new Rect(area.x + 22f, area.y + 48f, area.width - 44f, 24f),
                $"{unlocked} / {total} succès débloqués", goldStyle!);

            Rect progressBar = new Rect(area.x + 22f, area.y + 87f, area.width - 44f, 12f);
            CartoonUI.DrawRoundedRect(progressBar, ButtonBackground, 6);
            float progress = total == 0 ? 0f : (float)unlocked / total;
            if (progress > 0f)
            {
                CartoonUI.DrawRoundedRect(new Rect(progressBar.x, progressBar.y,
                    progressBar.width * progress, progressBar.height), Gold, 6);
            }

            float filtersY = area.y + 144f;
            float buttonWidth = Mathf.Min(152f, (area.width - 24f) / 3f);
            string[] filters = { "TOUS", "DÉBLOQUÉS", "VERROUILLÉS" };
            for (int i = 0; i < filters.Length; i++)
            {
                if (RoundedButton(new Rect(area.x + i * (buttonWidth + 10f),
                    filtersY, buttonWidth, 39f), filters[i], selectedFilter == i))
                {
                    selectedFilter = i;
                    scrollPosition = Vector2.zero;
                }
            }

            var filtered = all.Where(a =>
            {
                bool isUnlocked = AchievementManager.IsUnlocked(a.Id);
                bool statusMatches = selectedFilter == 0
                    || (selectedFilter == 1 && isUnlocked)
                    || (selectedFilter == 2 && !isUnlocked);
                bool categoryMatches = selectedCategory == 0
                    || a.Category == Categories[selectedCategory - 1];
                return statusMatches && categoryMatches;
            }).ToList();

            GUI.Label(new Rect(area.x + 2f, area.y + 193f, area.width - 4f, 28f),
                $"{filtered.Count} SUCCÈS", goldStyle!);

            Rect scrollArea = new Rect(area.x, area.y + 225f,
                area.width, Mathf.Max(0f, area.height - 225f));
            GUILayout.BeginArea(scrollArea);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            if (filtered.Count == 0)
                GUILayout.Label("Aucun succès pour ces filtres.", mutedStyle!);
            foreach (AchievementDefinition achievement in filtered)
            {
                DrawAchievementCard(achievement);
                GUILayout.Space(12f);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private static void DrawAchievementCard(AchievementDefinition achievement)
        {
            bool unlocked = AchievementManager.IsUnlocked(achievement.Id);
            bool secret = !unlocked && achievement.Visibility == AchievementVisibility.Secret;
            string name = secret ? "???" : achievement.Name;
            string description = secret ? "Succès secret"
                : !unlocked && achievement.Visibility == AchievementVisibility.Hint
                    ? "Indice : " + achievement.Hint : achievement.Description;
            string title = unlocked ? "Titre : " + achievement.Title : "Titre : ???";
            string symbol = secret ? "?" : achievement.Id switch
            {
                "first_death" => "X",
                "first_steps" => ">>",
                "curious" => "?",
                _ => "*"
            };

            Rect card = GUILayoutUtility.GetRect(100f, 124f, GUILayout.ExpandWidth(true));
            CartoonUI.DrawRoundedRect(card, CardBackground, 18);
            Rect iconRect = new Rect(card.x + 17f, card.y + 28f, 68f, 68f);
            CartoonUI.DrawRoundedRect(iconRect, ButtonBackground, 16);
            Texture2D? icon = secret ? null : AchievementIcons.Get(achievement.Id);
            if (icon != null) GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
            else GUI.Label(iconRect, symbol, iconStyle!);

            float contentX = card.x + 105f;
            float contentWidth = Mathf.Max(80f, card.width - 250f);
            GUI.Label(new Rect(contentX, card.y + 12f, contentWidth, 28f), name, textStyle!);
            GUI.Label(new Rect(contentX, card.y + 42f, card.width - 125f, 48f),
                description, mutedStyle!);
            GUI.Label(new Rect(contentX, card.y + 94f, card.width - 125f, 24f),
                title, goldStyle!);
            GUI.Label(new Rect(card.xMax - 127f, card.y + 12f, 115f, 28f),
                unlocked ? "OBTENU" : "VERROUILLÉ",
                unlocked ? statusStyle! : mutedStyle!);
        }

        private static void DrawTitles(Rect area)
        {
            CartoonUI.DrawRoundedRect(new Rect(area.x, area.y, area.width, 116f), Sidebar, 18);
            GUI.Label(new Rect(area.x + 24f, area.y + 15f, area.width - 230f, 35f),
                "MES TITRES", headingStyle!);
            string equipped = TitleManager.GetSelectedTitle();
            GUI.Label(new Rect(area.x + 24f, area.y + 58f, area.width - 230f, 27f),
                "TITRE ACTUEL : " + (string.IsNullOrEmpty(equipped) ? "AUCUN" : equipped), goldStyle!);
            if (RoundedButton(new Rect(area.xMax - 198f, area.y + 39f, 173f, 39f),
                "RETIRER LE TITRE"))
            {
                TitleManager.UnequipTitle();
            }

            var titles = TitleManager.GetUnlockedTitles();
            Rect scrollArea = new Rect(area.x, area.y + 140f,
                area.width, Mathf.Max(0f, area.height - 140f));
            GUILayout.BeginArea(scrollArea);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            if (titles.Count == 0)
                GUILayout.Label("Aucun titre débloqué pour le moment.", mutedStyle!);

            foreach (string title in titles)
            {
                bool isEquipped = title == equipped;
                Rect card = GUILayoutUtility.GetRect(100f, 78f, GUILayout.ExpandWidth(true));
                CartoonUI.DrawRoundedRect(card, CardBackground, 16);
                GUI.Label(new Rect(card.x + 24f, card.y + 23f, card.width - 215f, 30f),
                    title, textStyle!);
                if (RoundedButton(new Rect(card.xMax - 175f, card.y + 19f, 148f, 40f),
                    isEquipped ? "ÉQUIPÉ" : "ÉQUIPER", isEquipped) && !isEquipped)
                {
                    TitleManager.EquipTitle(title);
                }
                GUILayout.Space(12f);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
