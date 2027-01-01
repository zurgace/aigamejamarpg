using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Flow
{
    public static class FlowBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad()
        {
            RunState.Ensure();
            PauseMenu.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            Game.Audio.FlowAudio.Ensure();

            string scene = SceneManager.GetActiveScene().name;
            if (scene == GameFlow.BossScene)
            {
                if (UnityEngine.Object.FindAnyObjectByType<Sector1Flow>() == null)
                    new GameObject("Sector1Flow").AddComponent<Sector1Flow>();
                return;
            }

            if (scene == GameFlow.Sector1Scene)
            {
                if (UnityEngine.Object.FindAnyObjectByType<Game.Greybox.Sector1SkybridgeBootstrap>() == null)
                    new GameObject("Sector1SkybridgeBootstrap").AddComponent<Game.Greybox.Sector1SkybridgeBootstrap>();
                return;
            }

            FlowScreen? screen = scene switch
            {
                GameFlow.TitleScene => FlowScreen.Title,
                GameFlow.OpeningScene => FlowScreen.Opening,
                GameFlow.Sector3Scene => FlowScreen.Sector3,
                GameFlow.FinalScene => FlowScreen.Final,
                GameFlow.EndingScene => FlowScreen.Ending,
                _ => null
            };
            if (screen == null)
                return;

            if (UnityEngine.Object.FindAnyObjectByType<FlowScene>() == null)
            {
                var go = new GameObject("FlowScene");
                go.AddComponent<FlowScene>().screen = screen.Value;
            }

            if (Camera.main == null)
            {
                var cameraGo = new GameObject("Main Camera");
                cameraGo.tag = "MainCamera";
                cameraGo.AddComponent<Camera>();
                cameraGo.AddComponent<AudioListener>();
            }
        }
    }
}
