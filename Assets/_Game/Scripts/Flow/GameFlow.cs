using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Flow
{
    public static class GameFlow
    {
        public const string TitleScene = "Title";
        public const string OpeningScene = "Opening";
        public const string TutorialScene = "Tutorial";
        public const string HomeBaseScene = "HomeBase_Printer";
        public const string Sector1Scene = "Sector1_Skybridge";
        public const string Sector2Scene = "Sector2_Foundry";
        public const string BossScene = "Greybox_Arena";
        public const string Sector3Scene = "Sector3_Approach";
        public const string Sector3ArenaScene = "Sector3_Arena";
        public const string FinalScene = "Cradle_Chamber";
        public const string EndingScene = "Ending";

        public static void Load(string sceneName)
        {
            PauseMenu.ForceResume();
            PauseMenu.ResetStatics();
            PrinterStation.FinishOrClearPending();
            PrinterStation.ResetStatics();
            Time.timeScale = 1f;
            SceneManager.LoadScene(RemapForLoad(sceneName));
        }

        public static string RemapForLoad(string sceneName)
        {
            return RunState.RemapRetiredScene(sceneName);
        }

        public static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
