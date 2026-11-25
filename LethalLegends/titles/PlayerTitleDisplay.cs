
using System.Linq;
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
        private TextMesh? titleText;
        private Material? titleMaterial;

        private static readonly string[] UltimateSymbols =
        {
            "✦", "✧", "✶", "✷", "✹", "✺", "✳", "✴"
        };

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

            MeshRenderer renderer =
                titleObject.GetComponent<MeshRenderer>();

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

            UpdateTitle();
        }

        private void LateUpdate()
        {
            if (player == null ||
                titleObject == null ||
                titleText == null)
            {
                return;
            }

            UpdateTitle();

            Camera? camera = Camera.main;

            if (camera != null)
            {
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
        }

        private void UpdateTitle()
        {
            if (player == null || titleText == null)
                return;

            NetworkManager? manager = NetworkManager.Singleton;

            if (manager == null || !manager.IsListening)
            {
                titleText.text = "";
                titleText.gameObject.SetActive(false);
                return;
            }

            string title =
                TitleNetworkManager.GetPlayerTitle(
                    player.actualClientId
                );

            bool hasTitle = !string.IsNullOrEmpty(title);

            titleText.gameObject.SetActive(hasTitle);

            if (!hasTitle)
                return;

            AchievementDefinition? achievement =
                AchievementManager.GetAll()
                    .FirstOrDefault(a => a.Title == title);

            AchievementRarity rarity =
                achievement?.Rarity ?? AchievementRarity.Easy;

            if (rarity == AchievementRarity.Ultimate)
            {
                // Changement des symboles 10 fois par seconde.
                int frame = Mathf.FloorToInt(
                    Time.unscaledTime * 10f
                );

                int leftIndex =
                    frame % UltimateSymbols.Length;

                int rightIndex =
                    (frame * 3 + 2) % UltimateSymbols.Length;

                string left = UltimateSymbols[leftIndex];
                string right = UltimateSymbols[rightIndex];

                titleText.text =
                    $"{left} {title} {right}";
            }
            else
            {
                titleText.text = title;
            }

            titleText.color =
                TitleColorManager.GetColor(rarity);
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
