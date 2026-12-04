using LethalCompanyInputUtils.Api;
using UnityEngine.InputSystem;

namespace LethalLegends.Input
{
    public class LethalLegendsKeybinds : LcInputActions
    {
        [InputAction("<Keyboard>/k", Name = "Open achievements menu")]
        public InputAction ToggleAchievementsMenu { get; set; } = null!;
    }
}