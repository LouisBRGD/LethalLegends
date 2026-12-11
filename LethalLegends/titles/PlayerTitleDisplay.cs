
using LethalLegends.Localization;
using UnityEngine;
using Unity.Netcode;
using GameNetcodeStuff;
using LethalLegends.Achievements;

namespace LethalLegends.Titles
{
    public class PlayerTitleDisplay : MonoBehaviour
    {
        private PlayerControllerB? player;
        private GameObject? titleObject;
        private const float TitleRefreshInterval = 0.1f;
        private float nextTitleRefreshTime;
        private string cachedTitle = string.Empty;
        private string cachedLocalizedTitle = string.Empty;
        private bool cachedIsFrench;
        private AchievementRarity cachedRarity = AchievementRarity.Easy;
        private int lastUltimateFrame = -1;
        private TextMesh? titleText;
        private Material? titleMaterial;
        private static readonly string[] UltimateSymbols =
        {
            "✦", "✧", "✶", "✷", "✹", "✺", "✳", "✴"
        };
        private const float MaxTitleDistance = 15f;
        private const float VisibilityRefreshInterval = 0.2f;
        private float nextVisibilityRefreshTime;
        private MeshRenderer? titleRenderer;

        public void Initialize(PlayerControllerB targetPlayer)
        {
            if (titleObject != null)
                Destroy(titleObject);

            if (titleMaterial != null)
                Destroy(titleMaterial);

            player = targetPlayer;

            titleObject = new GameObject("LethalLegends_Title");

            titleObject.transform.SetParent(
                targetPlayer.transform,
                false
            );

            titleObject.transform.localPosition =
                new Vector3(0f, 2.85f, 0f);

            titleText = titleObject.AddComponent<TextMesh>();

            titleText.fontSize = 48;
            titleText.characterSize = 0.025f;
            titleText.anchor = TextAnchor.MiddleCenter;
            titleText.alignment = TextAlignment.Center;
            titleText.color = Color.white;

            MeshRenderer renderer = titleObject.GetComponent<MeshRenderer>();

            titleRenderer = renderer;
            titleRenderer.enabled = false;
            nextVisibilityRefreshTime = 0f;

            Shader shader = Shader.Find("GUI/Text Shader");

            if (shader != null)
            {
                titleMaterial = new Material(shader);

                if (titleText.font != null &&
                    titleText.font.material != null)
                {
                    titleMaterial.mainTexture =
                        titleText.font.material.mainTexture;
                }

                titleMaterial.color = Color.white;
                renderer.material = titleMaterial;
            }
            else
            {
                LethalLegendsPlugin.Log.LogWarning(
                    "Shader GUI/Text Shader introuvable."
                );
            }

            cachedTitle = string.Empty;
            cachedRarity = AchievementRarity.Easy;
            lastUltimateFrame = -1;
            nextTitleRefreshTime = 0f;

            UpdateTitle();
        }

        private void UpdateVisibility(Camera camera)
        {
            if (titleObject == null || titleRenderer == null)
                return;

            if (StartOfRound.Instance == null)
            {
                titleRenderer.enabled = false;
                return;
            }

            Vector3 origin = camera.transform.position;
            Vector3 target = titleObject.transform.position;
            Vector3 direction = target - origin;

            if (direction.sqrMagnitude >
                MaxTitleDistance * MaxTitleDistance)
            {
                titleRenderer.enabled = false;
                return;
            }

            bool obstructed = Physics.Linecast(
                origin,
                target,
                StartOfRound.Instance.collidersAndRoomMask,
                QueryTriggerInteraction.Ignore
            );

            titleRenderer.enabled = !obstructed;
        }

        private void LateUpdate()
        {
            if (player == null ||
                titleObject == null ||
                titleText == null)
                return;

            float currentTime = Time.unscaledTime;

            if (currentTime >= nextTitleRefreshTime)
            {
                nextTitleRefreshTime =
                    currentTime + TitleRefreshInterval;

                UpdateTitle();
            }

            if (!titleObject.activeSelf)
                return;

            if (cachedRarity == AchievementRarity.Ultimate)
            {
                titleText.color =
                    TitleColorManager.GetColor(cachedRarity);
            }

            Camera? camera = Camera.main;

            if (camera == null)
            {
                if (titleRenderer != null)
                    titleRenderer.enabled = false;

                return;
            }

            if (currentTime >= nextVisibilityRefreshTime)
            {
                nextVisibilityRefreshTime =
                    currentTime + VisibilityRefreshInterval;

                UpdateVisibility(camera);
            }

            Vector3 direction =
                camera.transform.position -
                titleObject.transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                titleObject.transform.rotation =
                    Quaternion.LookRotation(
                        -direction,
                        Vector3.up
                    );
            }
        }

        private static string ResolvePlayerTitle(PlayerControllerB player)
        {
            var round = StartOfRound.Instance;

            if (round == null || round.ClientPlayerList == null)
                return string.Empty;

            foreach (var entry in round.ClientPlayerList)
            {
                if ((ulong)entry.Value == player.playerClientId)
                {
                    return TitleNetworkManager.GetPlayerTitle(entry.Key);
                }
            }

            return string.Empty;
        }
        private void UpdateTitle()
        {
            if (player == null || titleText == null)
                return;

            NetworkManager? manager = NetworkManager.Singleton;

            string title =
                manager != null && manager.IsListening
                    ? ResolvePlayerTitle(player)
                    : string.Empty;

            bool hasTitle = !string.IsNullOrEmpty(title);

            if (titleText.gameObject.activeSelf != hasTitle)
            {
                titleText.gameObject.SetActive(hasTitle);
            }

            if (!hasTitle)
            {
                cachedTitle = string.Empty;
                lastUltimateFrame = -1;
                return;
            }

            bool titleChanged = cachedTitle != title;

            if (titleChanged)
            {
                cachedTitle = title;

                AchievementDefinition? achievement =
                    AchievementManager.GetAll()
                        .FirstOrDefault(a => a.Title == title);

                cachedRarity =
                    achievement?.Rarity ?? AchievementRarity.Easy;

                titleText.color =
                    TitleColorManager.GetColor(cachedRarity);
            }

            bool isFrench = LocalizationManager.IsFrench;

            if (titleChanged || cachedIsFrench != isFrench)
            {
                cachedIsFrench = isFrench;

                cachedLocalizedTitle =
                    TitleManager.GetLocalizedTitle(title);

                titleText.text = cachedLocalizedTitle;

                lastUltimateFrame = -1;
            }

            if (cachedRarity == AchievementRarity.Ultimate)
            {
                int frame = Mathf.FloorToInt(
                    Time.unscaledTime * 10f);

                if (frame == lastUltimateFrame)
                    return;

                lastUltimateFrame = frame;

                int leftIndex =
                    frame % UltimateSymbols.Length;

                int rightIndex =
                    (frame * 3 + 2) % UltimateSymbols.Length;

                titleText.text =
                    $"{UltimateSymbols[leftIndex]} " +
                    $"{cachedLocalizedTitle} " +
                    $"{UltimateSymbols[rightIndex]}";
            }
        }

        private void OnDestroy()
        {
            if (titleObject != null)
                Destroy(titleObject);

            if (titleMaterial != null)
                Destroy(titleMaterial);
        }
    }
}
