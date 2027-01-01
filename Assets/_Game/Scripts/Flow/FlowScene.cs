using Game.Data;
using UnityEngine;

namespace Game.Flow
{
    public enum FlowScreen
    {
        Title,
        Opening,
        Sector3,
        Final,
        Ending
    }

    /// <summary>
    /// IMGUI cards for the greybox flow scenes.
    /// </summary>
    public class FlowScene : MonoBehaviour
    {
        public FlowScreen screen;

        GirlData _hover;
        GirlData _picked;
        bool _kidnapping;
        string _lastHoverId;

        void Awake()
        {
            RunState.Ensure();
            PauseMenu.Ensure();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
        }

        void OnGUI()
        {
            if (PauseMenu.IsPaused)
                return;

            switch (screen)
            {
                case FlowScreen.Title:
                    DrawTitle();
                    break;
                case FlowScreen.Opening:
                    if (_kidnapping)
                        DrawKidnapping();
                    else
                        DrawPick();
                    break;
                case FlowScreen.Sector3:
                    DrawCard(
                        "Sector 3 — coming soon",
                        SectorBody("Crown Spire"),
                        "Continue",
                        () => GameFlow.Load(GameFlow.FinalScene));
                    break;
                case FlowScreen.Final:
                    DrawCard(
                        "Final confrontation — coming soon",
                        "The remaining rivals and the chosen girl wait at the bottom.",
                        "Continue",
                        () => GameFlow.Load(GameFlow.EndingScene));
                    break;
                case FlowScreen.Ending:
                    DrawEnding();
                    break;
            }
        }

        void DrawTitle()
        {
            DrawCard("Pairing Lounge", "Greybox flow skeleton. Start a run, or quit.", "Start", () =>
            {
                RunState.Ensure().ClearRun();
                GameFlow.Load(GameFlow.OpeningScene);
            }, "Quit", GameFlow.QuitGame);
        }

        void DrawPick()
        {
            var run = RunState.Ensure();
            GUI.Box(new Rect(40, 30, Screen.width - 80, Screen.height - 60), "Pick 1 of 8");
            GUI.Label(new Rect(60, 60, Screen.width - 120, 24), "Choose the girl for this run. The other rivals are drawn from the seed.");

            var girls = run.Girls();
            System.Array.Sort(girls, (a, b) => a.order.CompareTo(b.order));
            GirlData hovered = null;
            for (int i = 0; i < girls.Length; i++)
            {
                var girl = girls[i];
                if (girl == null)
                    continue;
                var rect = new Rect(80, 100 + i * 42, 360, 36);
                if (rect.Contains(Event.current.mousePosition))
                    hovered = girl;
                string label = girl.displayName + "  ·  " + girl.style;
                if (GUI.Button(rect, label))
                    _picked = girl;
            }

            if (hovered != null && hovered.id != _lastHoverId)
            {
                _lastHoverId = hovered.id;
                _hover = hovered;
                FlowEvents.RaiseSelectionHover(hovered.id);
            }

            if (_hover != null)
                GUI.Label(new Rect(470, 110, 420, 60), _hover.displayName + "\n" + _hover.style);
            if (_picked != null)
                GUI.Label(new Rect(470, 180, 420, 40), "Selected: " + _picked.displayName);

            GUI.enabled = _picked != null;
            if (GUI.Button(new Rect(470, 240, 200, 40), "Confirm"))
            {
                run.BeginRun(_picked);
                _kidnapping = true;
            }
            GUI.enabled = true;
        }

        void DrawKidnapping()
        {
            var run = RunState.Ensure();
            string chosen = string.IsNullOrEmpty(run.ChosenName) ? "her" : run.ChosenName;
            string sector1 = run.BossNameForSector("sector1");
            string sector3 = run.BossNameForSector("sector3");
            string body =
                "The other seven surround " + chosen + ".\n" +
                "Sector 1: " + sector1 + "\n" +
                "Sector 3: " + sector3 + "\n" +
                KidnappingLine(run, sector1) + "\n" +
                Banter.Format("We'll take {chosen} down to the cradle. The rest of you, hold your sectors.") + "\n" +
                "Run seed: " + (run.Lineup != null ? run.Lineup.seed : "");
            DrawCard("Kidnapping", body, "Continue", () => GameFlow.Load(GameFlow.Sector1Scene));
        }

        void DrawEnding()
        {
            var run = RunState.Ensure();
            string chosen = string.IsNullOrEmpty(run.ChosenName) ? "her" : run.ChosenName;
            string seed = run.Lineup != null ? run.Lineup.seed : "";
            string body =
                chosen + ": \"You came all the way down for me.\"\n" +
                "The lights shift. \"Now nobody else gets to choose. Not them. Not you.\"\n\n" +
                "Credits\nGreybox flow skeleton\nRun seed: " + seed;
            DrawCard("Ending", body, "Back to title", () =>
            {
                run.ClearRun();
                GameFlow.Load(GameFlow.TitleScene);
            });
        }

        static string KidnappingLine(RunState run, string sector1Name)
        {
            if (run.Lineup == null || run.Lineup.bossIds.Count == 0)
                return "";
            var girl = run.FindGirl(run.Lineup.bossIds[0]);
            if (girl == null || string.IsNullOrEmpty(girl.kidnapping))
                return sector1Name;
            return girl.displayName + ": " + Banter.Format(girl.kidnapping);
        }

        string SectorBody(string place)
        {
            var run = RunState.Ensure();
            string boss = run.BossNameForSector("sector3");
            string chosen = string.IsNullOrEmpty(run.ChosenName) ? "her" : run.ChosenName;
            return place + " is not built yet.\nDrawn guardian: " + boss + "\nChosen girl: " + chosen;
        }

        static void DrawCard(string title, string body, string primary, System.Action onPrimary, string secondary = null, System.Action onSecondary = null)
        {
            float w = 640f;
            float h = 320f;
            float x = Screen.width * 0.5f - w * 0.5f;
            float y = Screen.height * 0.5f - h * 0.5f;
            GUI.Box(new Rect(x, y, w, h), title);
            GUI.Label(new Rect(x + 24f, y + 40f, w - 48f, 180f), body);
            if (GUI.Button(new Rect(x + 24f, y + h - 64f, 180f, 36f), primary))
                onPrimary?.Invoke();
            if (!string.IsNullOrEmpty(secondary) && GUI.Button(new Rect(x + 220f, y + h - 64f, 180f, 36f), secondary))
                onSecondary?.Invoke();
        }
    }
}
