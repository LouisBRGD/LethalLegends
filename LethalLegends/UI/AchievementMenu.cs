using LethalLegends.Localization;
using UnityEngine;
using LethalLegends.Achievements;
using LethalLegends.Titles;
using LethalLegends.Persistence;
using System.Globalization;

namespace LethalLegends.UI
{
    public static class AchievementMenu
    {
        private static Vector2 scrollPosition = Vector2.zero;
        private static int selectedTab = 0;
        private static int selectedFilter = 0;
        private static int selectedCategory = 0;
        private static string searchQuery = string.Empty;
        private static string titleSearchQuery = string.Empty;
        private static int titleSort = 0;
        private static int selectedRarity = 0;
        private static readonly string[] RarityFiltersFr =
        {
            "TOUTES", "FACILE", "MOYEN", "DIFFICILE",
            "IMPOSSIBLE", "ULTIME"
        };

        private static readonly string[] RarityFiltersEn =
        {
            "ALL", "EASY", "MEDIUM", "HARD",
            "IMPOSSIBLE", "ULTIMATE"
        };

        private static readonly AchievementRarity[] Rarities =
        {
            AchievementRarity.Easy,
            AchievementRarity.Medium,
            AchievementRarity.Hard,
            AchievementRarity.Impossible,
            AchievementRarity.Ultimate
        };
        private static GUIStyle? searchStyle;
        private static readonly CompareInfo SearchComparer =
            CultureInfo.InvariantCulture.CompareInfo;
        private const CompareOptions SearchOptions =
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        private static bool resetConfirmationOpen;
        private static readonly Color Danger = new Color(0.65f, 0.18f, 0.20f, 1f);
        public static Action? OnClose;

        private static readonly string[] CategoryLabelsFr =
        {
            "TOUTES", "MORTS", "KILLS", "EXPLORATION",
            "SCRAP & ÉCONOMIE", "FUN & SECRETS", "DÉFIS LÉGENDAIRES"
        };

        private static readonly string[] CategoryLabelsEn =
        {
            "ALL", "DEATHS", "KILLS", "EXPLORATION",
            "SCRAP & ECONOMY", "FUN & SECRETS", "LEGENDARY CHALLENGES"
        };

        private static string[] CategoryLabels =>
            LocalizationManager.IsFrench
                ? CategoryLabelsFr
                : CategoryLabelsEn;

        private static readonly string[] FiltersFr =
        {
            "TOUS", "DÉBLOQUÉS", "VERROUILLÉS"
        };

        private static readonly string[] FiltersEn =
        {
            "ALL", "UNLOCKED", "LOCKED"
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
        private static GUIStyle? cardNameStyle;
        private static GUIStyle? cardDescriptionStyle;
        private static GUIStyle? cardTitleStyle;
        private static GUIStyle? cardStatusStyle;
        private static GUIStyle? rarityStyle;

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
            cardNameStyle ??= MakeStyle(18, Color.white, true, true, TextAnchor.MiddleCenter);
            cardDescriptionStyle ??= MakeStyle(14, Muted, false, true, TextAnchor.MiddleCenter);
            cardTitleStyle ??= MakeStyle(13, Gold, false, true, TextAnchor.MiddleCenter);
            cardStatusStyle ??= MakeStyle(12, Green, true, false, TextAnchor.MiddleCenter);
            rarityStyle ??= MakeStyle(12, Color.white, true, false, TextAnchor.MiddleCenter);
            searchStyle ??= new GUIStyle(GUI.skin.textField)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(12, 12, 0, 0)
            };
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

        private static bool DangerButton(Rect rect, string label)
        {
            CartoonUI.DrawRoundedRect(rect, Danger, 12);

            GUI.Label(rect, label, buttonStyle!);

            return GUI.Button(
                rect,
                GUIContent.none,
                GUIStyle.none
            );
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
                if (resetConfirmationOpen)
                {
                    DrawResetConfirmation(viewWidth, viewHeight);
                    return;
                }

                float margin = 32f;
                float headerBottom = 156f;
                GUI.Label(new Rect(margin, 22f, 500f, 48f), "LETHAL LEGENDS", titleStyle!);
                GUI.Label(new Rect(margin, 69f, 600f, 24f), T("TA COLLECTION DE SUCCÈS", "YOUR ACHIEVEMENT COLLECTION"), mutedStyle!);

                if (RoundedButton(
                    new Rect(viewWidth - 212f, 30f, 56f, 42f),
                    "EN",
                    !LocalizationManager.IsFrench))
                {
                    LocalizationManager.SetLanguage("en");
                }

                if (RoundedButton(
                    new Rect(viewWidth - 146f, 30f, 56f, 42f),
                    "FR",
                    LocalizationManager.IsFrench))
                {
                    LocalizationManager.SetLanguage("fr");
                }

                if (RoundedButton(new Rect(viewWidth - 76f, 30f, 44f, 42f), "X"))
                {
                    OnClose?.Invoke();
                    return;
                }

                float tabY = 103f;
                Rect resetButton = new Rect(
                    viewWidth - margin - 270f,
                    tabY,
                    270f,
                    43f
                );

                if (AchievementStorage.IsResetPending())
                {
                    GUI.Label(
                        resetButton,
                        T("RESET AU REDÉMARRAGE", "RESET ON RESTART"),
                        goldStyle!
                    );
                }
                else if (DangerButton(
                    resetButton,
                    T("RÉINITIALISER", "RESET PROGRESS")))
                {
                    resetConfirmationOpen = true;
                }
                if (RoundedButton(new Rect(margin, tabY, 205f, 43f), T("SUCCÈS", "ACHIEVEMENTS"), selectedTab == 0))
                {
                    selectedTab = 0;
                    scrollPosition = Vector2.zero;
                }
                if (RoundedButton(new Rect(margin + 219f, tabY, 205f, 43f), T("TITRES", "TITLES"), selectedTab == 1))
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

        // ============================================================
        // PROGRESSION RESET
        // ============================================================

        private static void DrawResetConfirmation(
            float viewWidth,
            float viewHeight)
        {
            CartoonUI.DrawRoundedRect(
                new Rect(0f, 0f, viewWidth, viewHeight),
                new Color(0f, 0f, 0f, 0.75f),
                0
            );

            const float width = 620f;
            const float height = 300f;

            Rect panel = new Rect(
                (viewWidth - width) / 2f,
                (viewHeight - height) / 2f,
                width,
                height
            );

            CartoonUI.DrawRoundedRect(panel, Sidebar, 20);

            GUI.Label(
                new Rect(panel.x + 30f, panel.y + 20f, width - 60f, 40f),
                T("Réinitialiser la progression", "Reset progression"),
                headingStyle!
            );

            GUI.Label(
                new Rect(panel.x + 30f, panel.y + 75f, width - 60f, 75f),
                T(
                    "Tous vos succès, compteurs et titres seront réinitialisés. Vos préférences seront conservées.",
                    "All your achievements, counters and titles will be reset. Your preferences will be preserved."
                ),
                mutedStyle!
            );

            GUI.Label(
                new Rect(panel.x + 30f, panel.y + 155f, width - 60f, 45f),
                T(
                    "Le reset prendra effet au prochain redémarrage du jeu.",
                    "The reset will take effect the next time you restart the game."
                ),
                mutedStyle!
            );

            if (RoundedButton(
                new Rect(panel.x + 30f, panel.y + 230f, 270f, 45f),
                T("ANNULER", "CANCEL")))
            {
                resetConfirmationOpen = false;
            }

            if (DangerButton(
                new Rect(panel.x + 320f, panel.y + 230f, 270f, 45f),
                T("CONFIRMER", "CONFIRM")))
            {
                AchievementStorage.RequestReset();
                resetConfirmationOpen = false;
            }
        }

        private static void DrawSidebar(Rect area)
        {
            CartoonUI.DrawRoundedRect(area, Sidebar, 20);
            GUI.Label(new Rect(area.x + 22f, area.y + 20f, area.width - 44f, 35f),
                T("CATÉGORIES", "CATEGORIES"), headingStyle!);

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

        private static bool ContainsSearch(string text, string query)
        {
            return !string.IsNullOrEmpty(text)
                && SearchComparer.IndexOf(
                    text,
                    query,
                    SearchOptions
                ) >= 0;
        }

        private static bool MatchesSearch(
            AchievementDefinition achievement,
            bool unlocked,
            string query)
        {
            if (string.IsNullOrEmpty(query))
                return true;

            if (!unlocked &&
                achievement.Visibility == AchievementVisibility.Secret)
            {
                return ContainsSearch(
                    T("Succès secret", "Secret achievement"),
                    query
                );
            }

            if (ContainsSearch(achievement.LocalizedName, query))
                return true;

            string description =
                !unlocked &&
                achievement.Visibility == AchievementVisibility.Hint
                    ? achievement.LocalizedHint
                    : achievement.LocalizedDescription;

            if (ContainsSearch(description, query))
                return true;

            return unlocked &&
                ContainsSearch(achievement.LocalizedTitle, query);
        }

        private static void DrawAchievements(Rect area)
        {
            var all = AchievementManager.GetAll().ToList();
            int total = all.Count;
            int unlocked = all.Count(a => AchievementManager.IsUnlocked(a.Id));

            CartoonUI.DrawRoundedRect(new Rect(area.x, area.y, area.width, 125f), Sidebar, 18);
            GUI.Label(new Rect(area.x + 22f, area.y + 13f, area.width - 44f, 34f),
                T("PROGRESSION", "PROGRESS"), headingStyle!);
            GUI.Label(new Rect(area.x + 22f, area.y + 48f, area.width - 44f, 24f),
                $"{unlocked} / {total} {T("succès débloqués", "achievements unlocked")}", goldStyle!);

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
            string[] filters = LocalizationManager.IsFrench
                ? FiltersFr
                : FiltersEn;
            for (int i = 0; i < filters.Length; i++)
            {
                if (RoundedButton(new Rect(area.x + i * (buttonWidth + 10f),
                    filtersY, buttonWidth, 39f), filters[i], selectedFilter == i))
                {
                    selectedFilter = i;
                    scrollPosition = Vector2.zero;
                }
            }
            float searchX = area.x
            + filters.Length * (buttonWidth + 10f)
            + 12f;

            float searchWidth = area.xMax - searchX - 49f;

            Rect searchRect = new Rect(
                searchX,
                filtersY,
                searchWidth,
                39f
            );

            GUI.SetNextControlName("AchievementSearch");

            string newSearchQuery = GUI.TextField(
                searchRect,
                searchQuery,
                100,
                searchStyle!
            );

            if (newSearchQuery != searchQuery)
            {
                searchQuery = newSearchQuery;
                scrollPosition = Vector2.zero;
            }

            if (string.IsNullOrEmpty(searchQuery) &&
                GUI.GetNameOfFocusedControl() != "AchievementSearch")
            {
                GUI.Label(
                    new Rect(
                        searchRect.x + 12f,
                        searchRect.y,
                        searchRect.width - 24f,
                        searchRect.height
                    ),
                    T("Rechercher...", "Search..."),
                    mutedStyle!
                );
            }

            if (RoundedButton(
                new Rect(area.xMax - 39f, filtersY, 39f, 39f),
                "X"))
            {
                searchQuery = string.Empty;
                scrollPosition = Vector2.zero;
                GUI.FocusControl(null);
            }

            float rarityY = filtersY + 49f;

            string[] rarityFilters = LocalizationManager.IsFrench
                ? RarityFiltersFr
                : RarityFiltersEn;

            float raritySpacing = 10f;

            float rarityButtonWidth =
                (area.width - (rarityFilters.Length - 1) * raritySpacing)
                / rarityFilters.Length;

            for (int i = 0; i < rarityFilters.Length; i++)
            {
                Rect rarityRect = new Rect(
                    area.x + i * (rarityButtonWidth + raritySpacing),
                    rarityY,
                    rarityButtonWidth,
                    39f
                );

                if (RoundedButton(
                    rarityRect,
                    rarityFilters[i],
                    selectedRarity == i))
                {
                    selectedRarity = i;
                    scrollPosition = Vector2.zero;
                }
            }

            string query = searchQuery.Trim();

            var filtered = all.Where(a =>
            {
                bool isUnlocked = AchievementManager.IsUnlocked(a.Id);

                bool statusMatches = selectedFilter == 0
                    || (selectedFilter == 1 && isUnlocked)
                    || (selectedFilter == 2 && !isUnlocked);

                bool categoryMatches = selectedCategory == 0
                    || a.Category == Categories[selectedCategory - 1];

                bool rarityMatches = selectedRarity == 0
                    || ((isUnlocked ||
                        a.Visibility != AchievementVisibility.Secret)
                        && a.Rarity == Rarities[selectedRarity - 1]);

                return statusMatches
                    && categoryMatches
                    && rarityMatches
                    && MatchesSearch(a, isUnlocked, query);

            }).ToList();

            GUI.Label(new Rect(area.x + 2f, area.y + 242f, area.width - 4f, 28f),
                $"{filtered.Count} {T("SUCCÈS", "ACHIEVEMENTS")}", goldStyle!);

            Rect scrollArea = new Rect(
                area.x,
                area.y + 274f,
                area.width,
                Mathf.Max(0f, area.height - 274f)
            );

            const float cardHeight = 266f;
            const float cardSpacing = 14f;
            const float minCardWidth = 220f;

            float availableWidth = scrollArea.width - 22f;

            int columns = Mathf.Clamp(
                Mathf.FloorToInt(
                    (availableWidth + cardSpacing) /
                    (minCardWidth + cardSpacing)
                ),
                1,
                4
            );

            float cardWidth =
                (availableWidth - (columns - 1) * cardSpacing) / columns;

            int rows = Mathf.CeilToInt(
                (float)filtered.Count / columns
            );

            float contentHeight = Mathf.Max(
                scrollArea.height - 1f,
                rows * (cardHeight + cardSpacing)
            );

            Rect contentRect = new Rect(
                0f,
                0f,
                availableWidth,
                contentHeight
            );

            scrollPosition = GUI.BeginScrollView(
                scrollArea,
                scrollPosition,
                contentRect,
                false,
                true
            );

            if (filtered.Count == 0)
            {
                GUI.Label(
                    new Rect(0f, 0f, availableWidth, 40f),
                    T("Aucun succès pour ces filtres.", "No achievements match these filters."),
                    mutedStyle!
                );
            }

            for (int i = 0; i < filtered.Count; i++)
            {
                int column = i % columns;
                int row = i / columns;

                Rect card = new Rect(
                    column * (cardWidth + cardSpacing),
                    row * (cardHeight + cardSpacing),
                    cardWidth,
                    cardHeight
                );

                DrawAchievementCard(filtered[i], card);
            }

            GUI.EndScrollView();
        }

        // ============================================================
        // ACHIEVEMENT GRID CARDS
        // ============================================================

        private static void DrawAchievementCard(
            AchievementDefinition achievement,
            Rect card)
        {
            bool unlocked =
                AchievementManager.IsUnlocked(achievement.Id);

            bool secret =
                !unlocked &&
                achievement.Visibility == AchievementVisibility.Secret;

            string name = secret
                ? "???"
                : achievement.LocalizedName;

            string description = secret
                ? T("Succès secret", "Secret achievement")
                : !unlocked &&
                  achievement.Visibility == AchievementVisibility.Hint
                    ? T("Indice : ", "Hint: ") + achievement.LocalizedHint
                    : achievement.LocalizedDescription;

            string title = unlocked
                ? T("Titre : ", "Title: ") + achievement.LocalizedTitle
                : T("Titre : ???", "Title: ???");

            string symbol = unlocked ? "*" : "?";

            // Card background
            Color background = unlocked
                ? CardBackground
                : Sidebar;

            Color rarityColor =
                AchievementRarityUI.GetColor(achievement.Rarity);

            if (secret)
            {
                rarityColor = Muted;
            }

            Color borderColor = unlocked
                ? rarityColor
                : Color.Lerp(rarityColor, Background, 0.65f);

            CartoonUI.DrawRoundedBorder(
                card,
                background,
                borderColor,
                16,
                2
            );

            // Achievement icon
            const float iconSize = 86f;

            Rect iconRect = new Rect(
                card.center.x - iconSize / 2f,
                card.y + 14f,
                iconSize,
                iconSize
            );

            CartoonUI.DrawRoundedBorder(
                iconRect,
                ButtonBackground,
                borderColor,
                14,
                2
            );

            // ============================================================
            // ACHIEVEMENT ICON VISIBILITY
            // ============================================================

            Texture2D? icon = unlocked
                ? AchievementIcons.Get(achievement.Id)
                : null;

            if (icon != null)
            {
                GUI.DrawTexture(
                    new Rect(
                        iconRect.x + 4f,
                        iconRect.y + 4f,
                        iconRect.width - 8f,
                        iconRect.height - 8f
                    ),
                    icon,
                    ScaleMode.ScaleToFit
                );
            }
            else
            {
                GUI.Label(iconRect, symbol, iconStyle!);
            }

            // Achievement name
            GUI.Label(
                new Rect(
                    card.x + 10f,
                    card.y + 106f,
                    card.width - 20f,
                    34f
                ),
                name,
                cardNameStyle!
            );

            // Achievement description
            DrawAdaptiveDescription(
                new Rect(
                    card.x + 12f,
                    card.y + 140f,
                    card.width - 24f,
                    54f
                ),
                description
            );

            // Associated title
            GUI.Label(
                new Rect(
                    card.x + 10f,
                    card.y + 194f,
                    card.width - 20f,
                    22f
                ),
                title,
                cardTitleStyle!
            );

            // ============================================================
            // ACHIEVEMENT PROGRESS / UNLOCK STATUS
            // ============================================================

            if (!unlocked && achievement.HasVisibleProgress)
            {
                DrawAchievementProgress(achievement, card, rarityColor);
            }
            else
            {
                // Unlock status
                Color previousStatusColor =
                    cardStatusStyle!.normal.textColor;

                cardStatusStyle.normal.textColor =
                    unlocked ? Green : Muted;

                GUI.Label(
                    new Rect(
                        card.x + 10f,
                        card.y + 216f,
                        card.width - 20f,
                        20f
                    ),
                    unlocked ? T("OBTENU", "UNLOCKED") : T("VERROUILLÉ", "LOCKED"),
                    cardStatusStyle
                );

                cardStatusStyle.normal.textColor =
                    previousStatusColor;
            }

            // ============================================================
            // RARITY LABEL
            // ============================================================
            rarityStyle!.normal.textColor = rarityColor;
            GUI.Label(
                new Rect(card.x + 10f, card.y + 238f, card.width - 20f, 20f),
                secret ? "???" : AchievementRarityUI.GetLabel(achievement.Rarity),
                rarityStyle
            );
        }
        private static void DrawAdaptiveDescription(Rect rect, string description)
        {
            GUIStyle style = cardDescriptionStyle!;

            int originalSize = style.fontSize;

            GUIContent content = new GUIContent(description);

            while (style.fontSize > 11 &&
                   style.CalcHeight(content, rect.width) > rect.height)
            {
                style.fontSize--;
            }

            GUI.Label(rect, content, style);

            style.fontSize = originalSize;
        }
        // ============================================================
        // ACHIEVEMENT PROGRESS BAR
        // ============================================================

        private static void DrawAchievementProgress(
            AchievementDefinition achievement,
            Rect card,
            Color rarityColor)
        {
            long target = achievement.ProgressTarget;
            long current = Math.Max(0L, Math.Min(target,
                AchievementProgressManager.GetCounter(achievement.ProgressKey)));

            float progress = (float)((double)current / target);
            string counter = $"{current} / {target}";
            float counterWidth = cardStatusStyle!.CalcSize(new GUIContent(counter)).x + 8f;

            Rect bar = new Rect(card.x + 14f, card.y + 222f,
                Mathf.Max(0f, card.width - 34f - counterWidth), 8f);

            CartoonUI.DrawRoundedRect(bar, ButtonBackground, 4);

            if (progress > 0f && bar.width > 0f)
            {
                CartoonUI.DrawRoundedRect(
                    new Rect(bar.x, bar.y, bar.width * progress, bar.height),
                    rarityColor, 4);
            }

            Color previousColor = cardStatusStyle.normal.textColor;
            cardStatusStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(card.xMax - 14f - counterWidth,
                card.y + 216f, counterWidth, 20f), counter, cardStatusStyle);
            cardStatusStyle.normal.textColor = previousColor;
        }

        private static void DrawTitles(Rect area)
        {
            CartoonUI.DrawRoundedRect(new Rect(area.x, area.y, area.width, 116f), Sidebar, 18);
            GUI.Label(new Rect(area.x + 24f, area.y + 15f, area.width - 230f, 35f),
                T("MES TITRES", "MY TITLES"), headingStyle!);
            string equipped = TitleManager.GetSelectedTitle();
            GUI.Label(new Rect(area.x + 24f, area.y + 58f, area.width - 230f, 27f),
                T("TITRE ACTUEL : ", "CURRENT TITLE: ") +
                (string.IsNullOrEmpty(equipped)
                    ? T("AUCUN", "NONE")
                    : TitleManager.GetLocalizedTitle(equipped)),
                goldStyle!);
            if (RoundedButton(new Rect(area.xMax - 198f, area.y + 39f, 173f, 39f),
                T("RETIRER LE TITRE", "UNEQUIP TITLE")))
            {
                TitleManager.UnequipTitle();
            }

            float filtersY = area.y + 132f;

            Rect searchRect = new Rect(
                area.x,
                filtersY,
                area.width - 229f,
                39f
            );

            GUI.SetNextControlName("TitleSearch");

            string newQuery = GUI.TextField(
                searchRect,
                titleSearchQuery,
                100,
                searchStyle!
            );

            if (newQuery != titleSearchQuery)
            {
                titleSearchQuery = newQuery;
                scrollPosition = Vector2.zero;
            }

            if (string.IsNullOrEmpty(titleSearchQuery) &&
                GUI.GetNameOfFocusedControl() != "TitleSearch")
            {
                GUI.Label(
                    new Rect(
                        searchRect.x + 12f,
                        searchRect.y,
                        searchRect.width - 24f,
                        searchRect.height
                    ),
                    T("Rechercher un titre...", "Search titles..."),
                    mutedStyle!
                );
            }

            if (RoundedButton(
                new Rect(area.xMax - 219f, filtersY, 39f, 39f),
                "X"))
            {
                titleSearchQuery = string.Empty;
                scrollPosition = Vector2.zero;
                GUI.FocusControl(null);
            }

            string sortLabel = titleSort switch
            {
                1 => "A - Z",
                2 => "Z - A",
                _ => T("PAR DÉFAUT", "DEFAULT")
            };

            if (RoundedButton(
                new Rect(area.xMax - 170f, filtersY, 170f, 39f),
                sortLabel))
            {
                titleSort = (titleSort + 1) % 3;
                scrollPosition = Vector2.zero;
            }

            string query = titleSearchQuery.Trim();

            var titles = TitleManager.GetUnlockedTitles()
                .Where(title =>
                    string.IsNullOrEmpty(query) ||
                    ContainsSearch(
                        TitleManager.GetLocalizedTitle(title),
                        query))
                .ToList();

            if (titleSort == 1)
            {
                titles.Sort((a, b) => SearchComparer.Compare(
                    TitleManager.GetLocalizedTitle(a),
                    TitleManager.GetLocalizedTitle(b),
                    SearchOptions));
            }
            else if (titleSort == 2)
            {
                titles.Sort((a, b) => SearchComparer.Compare(
                    TitleManager.GetLocalizedTitle(b),
                    TitleManager.GetLocalizedTitle(a),
                    SearchOptions));
            }
            Rect scrollArea = new Rect(area.x, area.y + 190f, area.width, Mathf.Max(0f, area.height - 190f));
            GUILayout.BeginArea(scrollArea);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            if (titles.Count == 0)
            {
                GUILayout.Label(
                    string.IsNullOrEmpty(query)
                        ? T(
                            "Aucun titre débloqué pour le moment.",
                            "No titles unlocked yet.")
                        : T(
                            "Aucun titre ne correspond à la recherche.",
                            "No titles match your search."),
                    mutedStyle!
                );
            }

            foreach (string title in titles)
            {
                bool isEquipped = title == equipped;
                Rect card = GUILayoutUtility.GetRect(100f, 78f, GUILayout.ExpandWidth(true));
                CartoonUI.DrawRoundedRect(card, CardBackground, 16);
                GUI.Label(new Rect(card.x + 24f, card.y + 23f, card.width - 215f, 30f),
                    TitleManager.GetLocalizedTitle(title), textStyle!);
                if (RoundedButton(new Rect(card.xMax - 175f, card.y + 19f, 148f, 40f),
                    isEquipped ? T("ÉQUIPÉ", "EQUIPPED") : T("ÉQUIPER", "EQUIP"), isEquipped) && !isEquipped)
                {
                    TitleManager.EquipTitle(title);
                }
                GUILayout.Space(12f);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private static string T(string french, string english)
        {
            return LocalizationManager.Translate(french, english);
        }
    }
}
