
using LethalCompanyInputUtils.Api;
using UnityEngine.InputSystem;

namespace LethalLegends.Input
{
    public class LethalLegendsKeybinds : LcInputActions
    {
        [InputAction("<Keyboard>/m", Name = "Afficher les succès")]
        public InputAction OpenAchievements { get; set; } = null!;

        [InputAction("<Keyboard>/k", Name = "Ouvrir le menu des succès")]
        public InputAction ToggleAchievementsMenu { get; set; } = null!;
    }
}
