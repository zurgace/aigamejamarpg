using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Flow
{
    /// <summary>
    /// Builds each flow scene after it loads. RuntimeInitializeOnLoad only covers
    /// the first scene, so later loads use SceneManager.sceneLoaded.
    /// </summary>
    public class FlowBootstrap : MonoBehaviour
    {
        static FlowBootstrap _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterFirstScene()
        {
            Ensure();
            _instance.Build(SceneManager.GetActiveScene());
        }

        static void Ensure()
        {
            if (_instance != null)
                return;
            var go = new GameObject("FlowBootstrap");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<FlowBootstrap>();
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Build(scene);
        }

        void Build(Scene scene)
        {
            RunState.Ensure();
            PauseMenu.Ensure();
            HomeBaseTravel.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            Game.Audio.FlowAudio.Ensure();

            string name = scene.name;
            if (name == GameFlow.BossScene)
            {
                if (FindAnyObjectByType<Sector1Flow>() == null)
                    new GameObject("Sector1Flow").AddComponent<Sector1Flow>();
                return;
            }

            if (name == GameFlow.TutorialScene)
            {
                if (FindAnyObjectByType<Game.Greybox.TutorialBootstrap>() == null)
                    new GameObject("TutorialBootstrap").AddComponent<Game.Greybox.TutorialBootstrap>();
                return;
            }

            if (name == GameFlow.HomeBaseScene)
            {
                if (FindAnyObjectByType<Game.Greybox.HomeBasePrinterBootstrap>() == null)
                    new GameObject("HomeBasePrinterBootstrap").AddComponent<Game.Greybox.HomeBasePrinterBootstrap>();
                return;
            }

            if (name == GameFlow.Sector1Scene)
            {
                if (FindAnyObjectByType<Game.Greybox.Sector1SkybridgeBootstrap>() == null)
                    new GameObject("Sector1SkybridgeBootstrap").AddComponent<Game.Greybox.Sector1SkybridgeBootstrap>();
                return;
            }

            if (name == GameFlow.Sector2Scene)
            {
                if (FindAnyObjectByType<Game.Greybox.Sector2FoundryBootstrap>() == null)
                    new GameObject("Sector2FoundryBootstrap").AddComponent<Game.Greybox.Sector2FoundryBootstrap>();
                return;
            }

            if (name == GameFlow.Sector3Scene)
            {
                if (FindAnyObjectByType<Game.Greybox.Sector3ApproachBootstrap>() == null)
                    new GameObject("Sector3ApproachBootstrap").AddComponent<Game.Greybox.Sector3ApproachBootstrap>();
                return;
            }

            if (name == GameFlow.Sector3ArenaScene)
            {
                if (FindAnyObjectByType<Game.Greybox.Sector3ArenaBootstrap>() == null)
                    new GameObject("Sector3ArenaBootstrap").AddComponent<Game.Greybox.Sector3ArenaBootstrap>();
                return;
            }

            if (name == GameFlow.Sector4Scene)
            {
                if (FindAnyObjectByType<Game.Greybox.Sector4LanternWardBootstrap>() == null)
                    new GameObject("Sector4LanternWardBootstrap").AddComponent<Game.Greybox.Sector4LanternWardBootstrap>();
                if (FindAnyObjectByType<Sector4Flow>() == null)
                    new GameObject("Sector4Flow").AddComponent<Sector4Flow>();
                return;
            }

            if (name == GameFlow.FinalScene)
            {
                if (FindAnyObjectByType<Game.Greybox.CradleChamberBootstrap>() == null)
                    new GameObject("CradleChamberBootstrap").AddComponent<Game.Greybox.CradleChamberBootstrap>();
                return;
            }

            FlowScreen? screen = name switch
            {
                GameFlow.TitleScene => FlowScreen.Title,
                GameFlow.OpeningScene => FlowScreen.Opening,
                GameFlow.EndingScene => FlowScreen.Ending,
                _ => null
            };
            if (screen == null)
                return;

            var existing = FindAnyObjectByType<FlowScene>();
            if (existing == null)
            {
                var go = new GameObject("FlowScene");
                existing = go.AddComponent<FlowScene>();
            }
            existing.screen = screen.Value;

            if (screen == FlowScreen.Opening && FindAnyObjectByType<Game.Greybox.PairingLoungeBootstrap>() == null)
                new GameObject("PairingLoungeBootstrap").AddComponent<Game.Greybox.PairingLoungeBootstrap>();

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
