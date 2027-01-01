using UnityEngine.InputSystem;

namespace Game.Flow
{
    /// <summary>
    /// Trailer capture option. Hides only the chosen girl's ending subtitle.
    /// </summary>
    public static class CaptureSettings
    {
        public static bool HideEndingSubtitles;

        public static void ToggleEndingSubtitles()
        {
            HideEndingSubtitles = !HideEndingSubtitles;
        }

        public static void PollHotkey()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame)
                ToggleEndingSubtitles();
        }
    }
}
