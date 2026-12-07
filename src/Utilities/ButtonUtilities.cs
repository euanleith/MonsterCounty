using Godot;

namespace MonsterCounty.Utilities
{
    public static class ButtonUtilities
    {
        public static void EnableButton(Button button)
        {
            button.Disabled = false;
            button.FocusMode = Control.FocusModeEnum.All;
        }
        
        public static void DisableButton(Button button)
        {
            button.Disabled = true;
            button.FocusMode = Control.FocusModeEnum.None;
        }
    }
}