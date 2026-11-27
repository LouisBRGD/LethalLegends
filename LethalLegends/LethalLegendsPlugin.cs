using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using LethalLegends.Achievements;
using LethalLegends.Persistence;
using LethalLegends.UI;
using LethalLegends.Input;
using LethalLegends.Titles;
using UnityEngine;
using UnityEngine.InputSystem;
using GameNetcodeStuff;
using Unity.Netcode;
using LethalLegends.Patches;
using LethalLegends.Tracking;

namespace LethalLegends
{
    [BepInPlugin("com.lethallegends.mod", "Lethal Legends", "0.1.0")]
    [BepInDependency("com.rune580.LethalCompanyInputUtils")]
    public class LethalLegendsPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log = null!;

        private LethalLegendsKeybinds? keybinds;
        private const float TitleScanInterval = 1f;
        private float nextTitleScanTime;
        private const float SaveInterval = 10f;
        private float nextSaveTime;
        private bool achievementsMenuOpen = false;

        // ============================================================
        // GAMEPLAY INPUT STATE
        // ============================================================

        private readonly List<InputAction> disabledGameplayActions = new();

        private PlayerControllerB? menuPlayer;
        private bool previousDisableLookInput;

        private static readonly string[] GameplayActions =
        {
            "Move",
            "Sprint",
            "Jump",
            "Crouch",
            "Interact",
            "ActivateItem",
            "ItemSecondaryUse",
            "ItemTertiaryUse",
            "Discard",
            "SwitchItem",
            "InspectItem",
            "Emote1",
            "Emote2",
            "UseUtilitySlot",
            "OpenMenu"
        };

        // Affichages des titres des joueurs du lobby
        private readonly Dictionary<ulong, PlayerTitleDisplay>
            playerTitleDisplays = new();

        private NetworkManager? activeNetworkManager;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo("Lethal Legends v0.1.0 chargé !");

            // Sauvegarde et chargement des succès
            AchievementStorage.Initialize(Config);
            AchievementManager.Initialize();

            // Sauvegarde et chargement du titre équipé
            TitleManager.Initialize(Config);

            // Chargement des icônes
            AchievementIcons.Initialize(BepInEx.Paths.PluginPath);

            // Chargement des sons
            AchievementSounds.Initialize(Config);

            // Safe Harmony patch loading
            Harmony harmony = new Harmony("com.lethallegends.mod");
            SafePatchLoader.ApplyAll(harmony);

            // Raccourcis clavier
            keybinds = new LethalLegendsKeybinds();

            keybinds.OpenAchievements.performed += OnOpenAchievements;
            keybinds.ToggleAchievementsMenu.performed +=
                OnToggleAchievementsMenu;

            // Bouton de fermeture du menu
            AchievementMenu.OnClose = CloseAchievementsMenu;

            Log.LogInfo("InputUtils : raccourcis enregistrés !");
        }

        private void Update()
        {
            if (Time.unscaledTime >= nextSaveTime)
            {
                nextSaveTime = Time.unscaledTime + SaveInterval;
                AchievementStorage.Flush();
            }
            NetworkManager? manager = NetworkManager.Singleton;

            if (manager == null || !manager.IsListening)
            {
                if (achievementsMenuOpen)
                {
                    CloseAchievementsMenu();
                }

                if (activeNetworkManager != null)
                {
                    TitleNetworkSync.Shutdown();
                    activeNetworkManager = null;
                    playerTitleDisplays.Clear();
                    nextTitleScanTime = 0f;
                    AchievementStorage.Flush();
                }

                return;
            }

            // Initialise la synchronisation une fois par session
            if (activeNetworkManager != manager)
            {
                TitleNetworkSync.Initialize(manager);
                activeNetworkManager = manager;

                Log.LogInfo("Réseau Lethal Legends initialisé !");

                // Envoie le titre si la connexion est établie
                if (manager.IsConnectedClient)
                {
                    TitleNetworkSync.SendLocalTitle();
                }
            }
            if (Time.unscaledTime < nextTitleScanTime)
                return;

            nextTitleScanTime = Time.unscaledTime + TitleScanInterval;

            // Attend que les personnages soient disponibles
            if (StartOfRound.Instance == null ||
                StartOfRound.Instance.allPlayerScripts == null)
            {
                return;
            }

            // Initialise l'affichage pour chaque personnage
            foreach (PlayerControllerB player in
                StartOfRound.Instance.allPlayerScripts)
            {
                if (player == null)
                    continue;

                ulong playerId = player.actualClientId;

                // Ignore les emplacements sans joueur connecté
                if (!player.isPlayerControlled)
                    continue;

                // Évite de recréer un affichage existant
                if (playerTitleDisplays.TryGetValue(
                    playerId,
                    out PlayerTitleDisplay existingDisplay))
                {
                    if (existingDisplay != null &&
                        existingDisplay.gameObject == player.gameObject)
                    {
                        continue;
                    }

                    playerTitleDisplays.Remove(playerId);
                }

                PlayerTitleDisplay display =
                    player.GetComponent<PlayerTitleDisplay>();

                if (display == null)
                {
                    display =
                        player.gameObject.AddComponent<PlayerTitleDisplay>();
                }

                display.Initialize(player);

                playerTitleDisplays[playerId] = display;

                Log.LogInfo(
                    $"Affichage du titre initialisé pour le joueur {playerId}"
                );
            }
        }

        // ============================================================
        // DEBUG ACHIEVEMENTS
        // ============================================================

        private void OnOpenAchievements(
            InputAction.CallbackContext context)
        {
            string[] testAchievements =
            {
                "first_death",
                "first_steps",
                "curious"
            };

            foreach (string achievementId in testAchievements)
            {
                if (!AchievementManager.IsUnlocked(achievementId))
                {
                    AchievementManager.Unlock(achievementId);

                    Log.LogInfo(
                        $"TEST : succès {achievementId} débloqué !"
                    );

                    return;
                }
            }

            // Notification de test avec une vraie icône
            AchievementNotification.Show(
                new AchievementDefinition(
                    "first_death",
                    "Notification de test",
                    "Test de notification avec icône.",
                    "Chair à canon"
                )
            );
        }

        // ============================================================
        // GAMEPLAY INPUT LOCK
        // ============================================================

        private void LockGameplayInput()
        {
            disabledGameplayActions.Clear();

            menuPlayer =
                GameNetworkManager.Instance?.localPlayerController;

            if (menuPlayer != null)
            {
                previousDisableLookInput = menuPlayer.disableLookInput;
                menuPlayer.disableLookInput = true;
            }

            foreach (string actionName in GameplayActions)
            {
                InputAction? action =
                    InputSystem.actions?.FindAction(actionName);

                if (action == null || !action.enabled)
                    continue;

                action.Disable();
                disabledGameplayActions.Add(action);
            }
        }

        private void UnlockGameplayInput()
        {
            foreach (InputAction action in disabledGameplayActions)
            {
                action.Enable();
            }

            disabledGameplayActions.Clear();

            if (menuPlayer != null)
            {
                menuPlayer.disableLookInput = previousDisableLookInput;
            }

            menuPlayer = null;
        }

        // ============================================================
        // MENU AVAILABILITY
        // ============================================================

        private bool CanOpenAchievementsMenu()
        {
            if (GameNetworkManager.Instance == null)
                return false;

            PlayerControllerB player =
                GameNetworkManager.Instance.localPlayerController;

            if (player == null)
                return false;

            // Terminal
            if (player.inTerminalMenu)
                return false;

            // Chat
            if (player.isTypingChat)
                return false;

            // Menu pause et autres interfaces utilisant le curseur
            if (Cursor.lockState != CursorLockMode.Locked)
                return false;

            if (Cursor.visible)
                return false;

            return true;
        }

        // ============================================================
        // ACHIEVEMENTS MENU TOGGLE
        // ============================================================

        private void OnToggleAchievementsMenu(
            InputAction.CallbackContext context)
        {
            if (achievementsMenuOpen)
            {
                CloseAchievementsMenu();
                return;
            }

            if (!CanOpenAchievementsMenu())
                return;

            achievementsMenuOpen = true;

            LockGameplayInput();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Log.LogInfo("Menu des succès ouvert.");
        }

        // ============================================================
        // MENU INPUT AND CURSOR MANAGEMENT
        // ============================================================

        private void LateUpdate()
        {
            DeathResolver.Tick();

            if (!achievementsMenuOpen)
                return;

            if (menuPlayer == null ||
                menuPlayer != GameNetworkManager.Instance?.localPlayerController)
            {
                CloseAchievementsMenu();
                return;
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            menuPlayer.disableLookInput = true;
        }

        private void CloseAchievementsMenu()
        {
            if (!achievementsMenuOpen)
                return;

            achievementsMenuOpen = false;

            UnlockGameplayInput();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Log.LogInfo("Menu des succès fermé.");
        }

        // ============================================================
        // GUI
        // ============================================================

        private void OnGUI()
        {
            AchievementNotification.Draw();

            if (achievementsMenuOpen)
            {
                AchievementMenu.Draw();
            }
        }

        // ============================================================
        // CLEANUP
        // ============================================================

        private void OnDestroy()
        {
            if (achievementsMenuOpen)
            {
                CloseAchievementsMenu();
            }

            DeathResolver.ResolvePendingDeath();
            AchievementStorage.Flush();

            if (keybinds != null)
            {
                keybinds.OpenAchievements.performed -=
                    OnOpenAchievements;

                keybinds.ToggleAchievementsMenu.performed -=
                    OnToggleAchievementsMenu;
            }

            AchievementMenu.OnClose = null;

            // Nettoyage réseau
            TitleNetworkSync.Shutdown();
            activeNetworkManager = null;

            // Nettoyage des références d'affichage
            playerTitleDisplays.Clear();
            nextTitleScanTime = 0f;
        }

        private void OnApplicationQuit()
        {
            AchievementStorage.Flush();
        }
    }
}