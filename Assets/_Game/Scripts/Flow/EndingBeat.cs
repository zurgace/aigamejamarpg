using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// Greybox ending after the Heptarch shutdown: cradle, reunion, red shift, mask slip, black, credits.
    /// </summary>
    public class EndingBeat : MonoBehaviour
    {
        float _time = -1f;
        Transform _chosen;
        Light _light;
        string _line = "";

        void Update()
        {
            if (PauseMenu.IsPaused)
                return;
            var boss = FindAnyObjectByType<HeptarchBossController>();
            if (_time < 0f)
            {
                if (boss != null && boss.FinalDeathblowStarted)
                    Begin();
                return;
            }

            _time += Time.unscaledDeltaTime;
            if (_time >= 2.5f)
                OpenCradle();
            if (_time >= 4.5f)
                ShowChosen();
            if (_time >= 5f && _time < 12f)
                _line = ChosenName() + ": \"You came all the way down for me.\"";
            if (_time >= 12f)
                ShiftRed();
            if (_time >= 13f && _time < 18f)
                _line = "Now nobody else gets to choose. Not them. Not you.";
            if (_time >= 18f)
                GameFlow.Load(GameFlow.EndingScene);
        }

        void Begin()
        {
            _time = 0f;
            _light = FindAnyObjectByType<Light>();
        }

        void OpenCradle()
        {
            var cradle = GameObject.Find("Cradle");
            if (cradle != null)
                cradle.transform.localScale = new Vector3(8f, 3f, 1.2f);
            var audio = Game.Audio.CinematicAudio.Ensure();
            audio.Play(audio.Bank != null ? audio.Bank.endingCradleOpen : null, 0.9f);
        }

        void ShowChosen()
        {
            if (_chosen != null)
                return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "ChosenGirl";
            go.transform.position = new Vector3(0f, 1.9f, 20f);
            var run = RunState.Instance;
            var girl = run != null ? run.FindGirl(run.ChosenId) : null;
            go.GetComponent<Renderer>().material.color = girl != null ? girl.palettePrimary : Color.white;
            _chosen = go.transform;
        }

        void ShiftRed()
        {
            if (_light != null)
                _light.color = Color.Lerp(_light.color, new Color(1f, 0.25f, 0.22f), Time.unscaledDeltaTime);
            var cam = Camera.main;
            if (cam != null && _time >= 18f - 0.05f)
                cam.backgroundColor = Color.black;
        }

        void OnGUI()
        {
            if (_time < 0f || _time >= 18f)
                return;
            if (!string.IsNullOrEmpty(_line) && !CaptureSettings.HideEndingSubtitles)
                GUI.Label(new Rect(40, Screen.height - 90, Screen.width - 80, 40), _line);
            if (_time >= 17.6f)
            {
                GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01((_time - 17.6f) / 0.4f));
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        static string ChosenName()
        {
            var run = RunState.Instance;
            return run != null && !string.IsNullOrEmpty(run.ChosenName) ? run.ChosenName : "She";
        }
    }
}
