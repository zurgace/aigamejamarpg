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
        bool _kidnappingCard;
        bool _hairSetup;
        int _hairIndex;
        string _lastHoverId;
        int _focus;
        bool _confirmLatch;

        void Awake()
        {
            RunState.Ensure();
            if (screen == FlowScreen.Title)
                Game.Greybox.Sector2FoundryBootstrap.DebugForceNoa = false;
            PauseMenu.Ensure();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
        }

        void Update()
        {
            if (PauseMenu.IsPaused)
                return;

            bool confirm = MenuNav.Confirm() && !_confirmLatch;
            if (MenuNav.Confirm())
                _confirmLatch = true;
            else
                _confirmLatch = false;

            switch (screen)
            {
                case FlowScreen.Title:
                    if (_hairSetup)
                    {
                        if (MenuNav.Left())
                            _hairIndex = (_hairIndex + HairPalette.Colors.Length - 1) % HairPalette.Colors.Length;
                        if (MenuNav.Right())
                            _hairIndex = (_hairIndex + 1) % HairPalette.Colors.Length;
                        if (confirm)
                        {
                            HairPalette.Save(_hairIndex);
                            RunState.Ensure().ClearRun();
                            GameFlow.Load(GameFlow.OpeningScene);
                        }
                    }
                    else
                    {
                        _focus = MenuNav.Move(_focus, 2);
                        if (confirm)
                        {
                            if (_focus == 0)
                            {
                                _hairSetup = true;
                                _hairIndex = HairPalette.Load();
                                _confirmLatch = true;
                            }
                            else
                                GameFlow.QuitGame();
                        }
                    }
                    break;
                case FlowScreen.Opening:
                    if (_kidnappingCard)
                    {
                        _focus = MenuNav.Move(_focus, 1);
                        if (confirm)
                            ContinueFromKidnapping();
                    }
                    else if (_kidnapping)
                    {
                    }
                    else
                    {
                        var girls = RunState.Ensure().PickableGirls();
                        System.Array.Sort(girls, (a, b) => a.order.CompareTo(b.order));
                        _focus = MenuNav.Move(_focus, girls.Length + 1);
                        if (_focus < girls.Length && girls[_focus] != null)
                            SetHover(girls[_focus]);
                        if (confirm)
                        {
                            if (_focus < girls.Length)
                                _picked = girls[_focus];
                            else
                                ConfirmPick();
                        }
                    }
                    break;
                case FlowScreen.Final:
                    if (confirm)
                        GameFlow.Load(GameFlow.EndingScene);
                    break;
                case FlowScreen.Ending:
                    if (confirm)
                    {
                        RunState.Ensure().ClearRun();
                        GameFlow.Load(GameFlow.TitleScene);
                    }
                    break;
            }
        }

        void SetHover(GirlData girl)
        {
            if (girl == null)
                return;
            _hover = girl;
            if (_hover.id != _lastHoverId)
            {
                _lastHoverId = _hover.id;
                FlowEvents.RaiseSelectionHover(_hover.id);
            }
        }

        public void ShowKidnappingCard()
        {
            _kidnapping = true;
            _kidnappingCard = true;
            _focus = 0;
            _confirmLatch = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void ContinueFromKidnapping()
        {
            GameFlow.Load(GameFlow.TutorialScene);
        }

        void ConfirmPick()
        {
            if (_picked == null || _picked.id == "G9" || _kidnapping)
                return;
            RunState.Ensure().BeginRun(_picked);
            _kidnapping = true;
            _focus = 0;
            _confirmLatch = true;
            Game.Greybox.PairingLoungeBootstrap.Instance?.BeginAfterPick();
        }

        void OnGUI()
        {
            if (PauseMenu.IsPaused)
                return;

            switch (screen)
            {
                case FlowScreen.Title:
                    if (_hairSetup)
                        DrawHairSetup();
                    else
                        DrawTitle();
                    break;
                case FlowScreen.Opening:
                    if (_kidnappingCard)
                        DrawKidnapping();
                    else if (!_kidnapping)
                        DrawPick();
                    break;
                case FlowScreen.Sector3:
                    if (MenuNav.Confirm())
                        GameFlow.Load(GameFlow.FinalScene);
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
                _hairSetup = true;
                _hairIndex = HairPalette.Load();
                _confirmLatch = true;
            }, "Quit", GameFlow.QuitGame, _focus);
        }

        void DrawHairSetup()
        {
            float w = 520f;
            float h = 220f;
            var area = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
            int next = HairPicker.Draw(_hairIndex, area);
            if (next != _hairIndex)
                _hairIndex = next;
            if (GUI.Button(new Rect(area.x + 24f, area.y + h - 48f, 180f, 32f), "Continue"))
            {
                HairPalette.Save(_hairIndex);
                RunState.Ensure().ClearRun();
                GameFlow.Load(GameFlow.OpeningScene);
            }
        }

        void DrawPick()
        {
            var run = RunState.Ensure();
            GUI.Box(new Rect(40, 30, Screen.width - 80, Screen.height - 60), "Pick 1 of 8");
            GUI.Label(new Rect(60, 60, Screen.width - 120, 24), "Choose the House you will marry into.");

            var girls = run.PickableGirls();
            System.Array.Sort(girls, (a, b) => a.order.CompareTo(b.order));

            GirlData hovered = null;
            for (int i = 0; i < girls.Length; i++)
            {
                var girl = girls[i];
                if (girl == null)
                    continue;
                var rect = new Rect(80, 92 + i * 36, 360, 32);
                if (rect.Contains(Event.current.mousePosition))
                    hovered = girl;
                string label = girl.displayName + "  ·  " + girl.style;
                var old = GUI.color;
                if (_focus == i)
                    GUI.color = new Color(0.75f, 0.9f, 1f);
                if (GUI.Button(rect, label))
                {
                    _picked = girl;
                    _focus = i;
                }
                GUI.color = old;
            }

            if (hovered != null)
                SetHover(hovered);

            if (_hover != null)
                GUI.Label(new Rect(470, 110, 420, 72), _hover.displayName + "\nHouse " + _hover.displayName + "\n" + _hover.style);
            if (_picked != null)
                GUI.Label(new Rect(470, 180, 420, 40), "Selected: " + _picked.displayName);

            GUI.enabled = _picked != null;
            var confirmColor = GUI.color;
            if (_focus == girls.Length)
                GUI.color = new Color(0.75f, 0.9f, 1f);
            string confirmLabel = _picked != null ? "Become engaged to " + _picked.displayName : "Become engaged";
            if (GUI.Button(new Rect(470, 240, 280, 40), confirmLabel))
                ConfirmPick();
            GUI.color = confirmColor;
            GUI.enabled = true;
        }

        void DrawKidnapping()
        {
            var run = RunState.Ensure();
            string chosen = string.IsNullOrEmpty(run.ChosenName) ? "her" : run.ChosenName;
            string sector1 = run.BossNameForSector("sector1");
            string sector2 = run.BossNameForSector("sector2");
            string sector3 = run.BossNameForSector("sector3");
            string body =
                "The seven rival Houses surround your bride, " + chosen + ".\n" +
                "Sector 1 fight: " + sector1 + "\n" +
                "Sector 2 fight: " + sector2 + "\n" +
                "Sector 3 fight: " + sector3 + "\n" +
                KidnappingLine(run, sector1) + "\n" +
                KidnappingLine(run, sector2) + "\n" +
                KidnappingLine(run, sector3) + "\n" +
                Banter.Format("We'll take {chosen} to the cradle. Fight alone; the treaty says so.") + "\n" +
                "Treaty: cross their lands and defeat their champions to win her back.\n" +
                "Run seed: " + (run.Lineup != null ? run.Lineup.seed : "");
            DrawCard("Kidnapping", body, "Continue", ContinueFromKidnapping);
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

        static string KidnappingLine(RunState run, string bossName)
        {
            var girls = run.PickableGirls();
            if (girls != null)
            {
                foreach (var girl in girls)
                {
                    if (girl != null && girl.displayName == bossName && !string.IsNullOrEmpty(girl.kidnapping))
                        return girl.displayName + ": " + Banter.Format(girl.kidnapping);
                }
            }
            return bossName;
        }

        string SectorBody(string place)
        {
            var run = RunState.Ensure();
            string boss = run.BossNameForSector("sector3");
            string chosen = string.IsNullOrEmpty(run.ChosenName) ? "her" : run.ChosenName;
            return place + " is not built yet.\nDrawn guardian: " + boss + "\nChosen girl: " + chosen;
        }

        static void DrawCard(string title, string body, string primary, System.Action onPrimary, string secondary = null, System.Action onSecondary = null, int focus = 0)
        {
            float w = 640f;
            float h = 320f;
            float x = Screen.width * 0.5f - w * 0.5f;
            float y = Screen.height * 0.5f - h * 0.5f;
            GUI.Box(new Rect(x, y, w, h), title);
            GUI.Label(new Rect(x + 24f, y + 40f, w - 48f, 180f), body);
            var old = GUI.color;
            if (focus == 0)
                GUI.color = new Color(0.75f, 0.9f, 1f);
            if (GUI.Button(new Rect(x + 24f, y + h - 64f, 180f, 36f), primary))
                onPrimary?.Invoke();
            GUI.color = old;
            if (!string.IsNullOrEmpty(secondary))
            {
                if (focus == 1)
                    GUI.color = new Color(0.75f, 0.9f, 1f);
                if (GUI.Button(new Rect(x + 220f, y + h - 64f, 180f, 36f), secondary))
                    onSecondary?.Invoke();
                GUI.color = old;
            }
        }
    }
}
