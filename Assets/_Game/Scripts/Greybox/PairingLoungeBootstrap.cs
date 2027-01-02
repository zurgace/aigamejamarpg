using Game.Data;
using Game.Flow;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// 3D Pairing Lounge cutscene set. The player does not walk here.
    /// </summary>
    public class PairingLoungeBootstrap : MonoBehaviour
    {
        public static PairingLoungeBootstrap Instance { get; private set; }

        Camera _camera;
        Transform _chosen;
        Transform _drone;
        Transform _hatch;
        Transform _hatchLeafA;
        Transform _hatchLeafB;
        Transform _katana;
        readonly Transform[] _rivals = new Transform[8];
        float _time;
        bool _playing;
        bool _sweet;
        string _line = "";

        void Awake()
        {
            Instance = this;
            GreyboxPlay.EnsureLight();
            BuildRoom();
            MiyakoHealer.Place(new Vector3(9.5f, 0f, -8.5f), "lounge");
            EnsureCamera();
            Frame(new Vector3(0f, 1.8f, -11.2f), new Vector3(0f, 1.3f, 0f), 43f);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update()
        {
            if (!_playing)
                return;
            if (PauseMenu.IsPaused)
                return;
            if (SkipPressed())
            {
                Finish();
                return;
            }

            _time += Time.unscaledDeltaTime;
            if (_sweet)
            {
                _line = EngagementLine();
                Frame(new Vector3(0f, 1.8f, -11.2f), new Vector3(0f, 1.3f, 0f), 43f);
                if (_time >= 5f)
                {
                    _sweet = false;
                    _time = 0f;
                    PlaceKidnapping();
                }
                return;
            }

            if (_sweet == false && _time <= Time.unscaledDeltaTime + 0.001f)
            {
                var audio = Game.Audio.CinematicAudio.Ensure();
                audio.Play(audio.Bank != null ? audio.Bank.loungeRivalAppear : null, 0.85f);
            }
            TickKidnapping();
            TickCinematicCues();
        }

        int _lastBossCue = -1;
        bool _hatchOpenPlayed;
        bool _hatchClosePlayed;
        bool _rackPlayed;
        bool _dropPlayed;

        void TickCinematicCues()
        {
            if (_sweet)
                return;
            var audio = Game.Audio.CinematicAudio.Ensure();
            var bank = audio.Bank;
            if (bank == null)
                return;
            int boss = _time < 3f ? -1 : _time < 6f ? 0 : _time < 9f ? 1 : _time < 12f ? 2 : -1;
            if (boss >= 0 && boss != _lastBossCue)
            {
                _lastBossCue = boss;
                audio.Play(bank.loungeSectorCard, 0.65f);
            }
            if (!_hatchOpenPlayed && _time >= 16f)
            {
                _hatchOpenPlayed = true;
                audio.Play(bank.loungeHatchOpen, 0.9f);
            }
            if (!_hatchClosePlayed && _time >= 18.4f)
            {
                _hatchClosePlayed = true;
                audio.Play(bank.loungeHatchClose, 0.9f);
            }
            if (!_rackPlayed && _time >= 19f)
            {
                _rackPlayed = true;
                audio.Play(bank.loungeRackRelease, 0.85f);
            }
            if (!_dropPlayed && _time >= 21f)
            {
                _dropPlayed = true;
                audio.Play(bank.loungeKatanaDrop, 0.9f);
            }
        }

        public void BeginAfterPick()
        {
            _playing = true;
            _sweet = true;
            _time = 0f;
            var audio = Game.Audio.CinematicAudio.Ensure();
            audio.StartLoungeAir();
            audio.Play(audio.Bank != null ? audio.Bank.loungeChosenAppear : null, 0.8f);
        }

        void TickKidnapping()
        {
            // Kidnapping shows all three saved bosses, then the drone exits through the floor hatch.
            if (_time < 3f)
            {
                _line = "The seven rival Houses surround your bride, " + ChosenName() + ".";
                Frame(new Vector3(-7.5f, 4f, -6.5f), new Vector3(0f, 1f, 0f), 36f);
            }
            else if (_time < 12f)
            {
                int boss = _time < 6f ? 0 : _time < 9f ? 1 : 2;
                StepBoss(boss);
                _line = BossLine(boss);
                Frame(new Vector3(-7.5f, 4f, -6.5f), new Vector3(0f, 1f, 0f), 36f);
            }
            else if (_time < 16f)
            {
                float u = Mathf.InverseLerp(12f, 16f, _time);
                if (_drone != null)
                    _drone.position = Vector3.Lerp(new Vector3(0f, 6f, 0f), new Vector3(0f, 1.1f, 0f), u);
                if (_time < 12f)
                    StepBossesBack(Mathf.InverseLerp(11f, 12f, _time));
                else
                    StepBossesBack(1f);
                _line = "We'll take " + ChosenName() + " to the cradle. Fight alone; the treaty says so.";
                Frame(new Vector3(-7.5f, 4f, -6.5f), new Vector3(0f, 1f, 0f), 36f);
            }
            else if (_time < 19f)
            {
                StepBossesBack(1f);
                float open = Mathf.Clamp01((_time - 16f) / 0.6f);
                SetHatch(open);
                if (_time >= 16.6f)
                {
                    float u = Mathf.InverseLerp(16.6f, 18.4f, _time);
                    if (_drone != null)
                        _drone.position = Vector3.Lerp(new Vector3(0f, 1.1f, 0f), new Vector3(0f, -4f, 0f), u);
                    if (_chosen != null)
                        _chosen.position = Vector3.Lerp(new Vector3(0f, 0.9f, 0f), new Vector3(0f, -3.2f, 0f), u);
                }
                if (_time >= 18.4f)
                    SetHatch(1f - Mathf.Clamp01((_time - 18.4f) / 0.6f));
                _line = "The drone carries her down through the floor hatch.";
                Frame(new Vector3(-7.5f, 4f, -6.5f), new Vector3(0f, 1f, 0f), 36f);
            }
            else
            {
                if (_katana != null)
                    _katana.position = Vector3.Lerp(new Vector3(11.8f, 1.5f, 0f), new Vector3(10f, 0.2f, 0f), Mathf.InverseLerp(19f, 21f, _time));
                _line = _time >= 24.2f
                    ? "Treaty: cross their lands and defeat their champions to win her back."
                    : "The katana drops.";
                Frame(new Vector3(6.5f, 2f, 5f), new Vector3(11.8f, 1.2f, 0f), 29.4f);
                if (_time >= 22f)
                    Finish();
            }
        }

        void Finish()
        {
            _playing = false;
            Game.Audio.CinematicAudio.Ensure().StopLoungeAir();
            var run = RunState.Ensure();
            run.SetCheckpoint("T0", GameFlow.TutorialScene, new Vector3(0f, 0.9f, 2f));
            var flow = FindAnyObjectByType<FlowScene>();
            if (flow != null)
                flow.ShowKidnappingCard();
            else
                GameFlow.Load(GameFlow.TutorialScene);
        }

        void SetHatch(float open)
        {
            open = Mathf.Clamp01(open);
            if (_hatchLeafA != null)
                _hatchLeafA.localPosition = new Vector3(0f, 0.05f, 1f + open * 2f);
            if (_hatchLeafB != null)
                _hatchLeafB.localPosition = new Vector3(0f, 0.05f, -1f - open * 2f);
        }

        void StepBossesBack(float u)
        {
            var run = RunState.Ensure();
            if (run.Lineup == null)
                return;
            u = Mathf.Clamp01(u);
            float radius = Mathf.Lerp(2.25f, 3.6f, u);
            for (int i = 0; i < run.Lineup.bossIds.Count && i < 3; i++)
            {
                string id = run.Lineup.bossIds[i];
                var girl = run.FindGirl(id);
                string name = girl != null ? girl.displayName : id;
                foreach (var rival in _rivals)
                {
                    if (rival == null || !rival.name.Contains(name))
                        continue;
                    Vector3 flat = rival.position;
                    flat.y = 0f;
                    if (flat.sqrMagnitude < 0.01f)
                        continue;
                    Vector3 dest = flat.normalized * radius;
                    dest.y = 0.9f;
                    rival.position = dest;
                }
            }
        }

        void BuildRoom()
        {
            GreyboxPlay.CylinderFloor("LoungeFloor", 24f, new Color(0.85f, 0.85f, 0.83f));
            var inlay = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            inlay.name = "DisplayInlay";
            inlay.transform.position = new Vector3(0f, 0.02f, 0f);
            inlay.transform.localScale = new Vector3(12f, 0.02f, 12f);
            inlay.GetComponent<Renderer>().material.color = new Color(0.14f, 0.14f, 0.16f);
            Destroy(inlay.GetComponent<Collider>());

            GreyboxPlay.RingWalls("LoungeWall_", 12f, 10f);
            var ceiling = GreyboxPlay.Box("LoungeCeiling", new Vector3(0f, 10f, 0f), new Vector3(24f, 0.4f, 24f), new Color(0.78f, 0.80f, 0.82f));
            ceiling.GetComponent<Renderer>().enabled = false;

            var girls = RunState.Ensure().PickableGirls();
            System.Array.Sort(girls, (a, b) => a.order.CompareTo(b.order));
            int portraitCount = girls != null ? Mathf.Min(8, girls.Length) : 0;
            for (int i = 0; i < portraitCount; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Sin(angle) * 5f, 1.2f, Mathf.Cos(angle) * 5f);
                var frame = GreyboxPlay.Box("Portrait_P" + (i + 1), pos, new Vector3(1f, 2.4f, 0.2f), girls[i] != null ? girls[i].palettePrimary : Color.gray);
                frame.transform.LookAt(new Vector3(0f, 1.2f, 0f));
            }

            var rack = GreyboxPlay.Box("KatanaRack", new Vector3(11.875f, 1.5f, 0f), new Vector3(0.25f, 1.5f, 2f), new Color(0.55f, 0.45f, 0.28f));
            _katana = GreyboxPlay.Box("Katana", new Vector3(11.8f, 1.5f, 0f), new Vector3(0.08f, 0.08f, 1.1f), new Color(0.75f, 0.75f, 0.78f)).transform;

            var hatchRoot = new GameObject("FloorHatch");
            _hatch = hatchRoot.transform;
            _hatchLeafA = GreyboxPlay.Box("HatchLeaf_A", new Vector3(0f, 0.05f, 1f), new Vector3(4f, 0.1f, 2f), new Color(0.14f, 0.14f, 0.16f)).transform;
            _hatchLeafB = GreyboxPlay.Box("HatchLeaf_B", new Vector3(0f, 0.05f, -1f), new Vector3(4f, 0.1f, 2f), new Color(0.14f, 0.14f, 0.16f)).transform;
            _hatchLeafA.SetParent(_hatch, true);
            _hatchLeafB.SetParent(_hatch, true);
            _drone = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
            _drone.name = "CaptureDrone";
            _drone.position = new Vector3(0f, 6f, 0f);
            _drone.localScale = new Vector3(2.4f, 1.1f, 2.4f);
            _drone.GetComponent<Renderer>().material.color = new Color(0.35f, 0.38f, 0.42f);
            Destroy(_drone.GetComponent<Collider>());

            _chosen = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            _chosen.name = "ChosenGirl";
            _chosen.position = new Vector3(0f, 0.9f, 0f);
        }

        void PlaceKidnapping()
        {
            var run = RunState.Ensure();
            var chosen = run.FindGirl(run.ChosenId);
            if (_chosen != null && chosen != null)
                _chosen.GetComponent<Renderer>().material.color = chosen.palettePrimary;

            int rival = 0;
            foreach (var girl in run.Girls())
            {
                if (girl == null || girl.id == run.ChosenId || girl.id == "G9" || rival >= 7)
                    continue;
                float angle = (180f + (rival + 0.5f) * 360f / 7f) * Mathf.Deg2Rad;
                var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = "Rival_" + girl.displayName;
                body.transform.position = new Vector3(Mathf.Sin(angle) * 3.6f, 0.9f, Mathf.Cos(angle) * 3.6f);
                body.transform.LookAt(new Vector3(0f, 0.9f, 0f));
                body.GetComponent<Renderer>().material.color = girl.palettePrimary;
                _rivals[rival] = body.transform;
                rival++;
            }
        }

        void StepBoss(int index)
        {
            var run = RunState.Ensure();
            if (run.Lineup == null || index >= run.Lineup.bossIds.Count)
                return;
            string id = run.Lineup.bossIds[index];
            foreach (var rival in _rivals)
            {
                if (rival == null || !rival.name.Contains(run.FindGirl(id)?.displayName ?? id))
                    continue;
                Vector3 flat = rival.position;
                flat.y = 0f;
                if (flat.sqrMagnitude < 0.01f)
                    continue;
                Vector3 dest = flat.normalized * 2.25f;
                dest.y = 0.9f;
                rival.position = Vector3.MoveTowards(rival.position, dest, Time.unscaledDeltaTime * 2f);
            }
        }

        string BossLine(int index)
        {
            var run = RunState.Ensure();
            if (run.Lineup == null || index >= run.Lineup.bossIds.Count)
                return "";
            var girl = run.FindGirl(run.Lineup.bossIds[index]);
            if (girl == null)
                return "";
            return girl.displayName + ": " + Banter.Format(girl.kidnapping);
        }

        void EnsureCamera()
        {
            _camera = Camera.main;
            if (_camera == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                _camera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
        }

        void Frame(Vector3 position, Vector3 lookAt, float verticalFov)
        {
            if (_camera == null)
                return;
            _camera.transform.position = position;
            _camera.transform.LookAt(lookAt);
            _camera.fieldOfView = verticalFov;
        }

        static bool SkipPressed()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame && !keyboard.escapeKey.wasPressedThisFrame)
                return true;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            return pad != null && pad.buttonSouth.wasPressedThisFrame;
        }

        static string EngagementLine()
        {
            string name = ChosenName();
            return name switch
            {
                "Lian" => "I accept. Tomorrow, you marry into my House. Stand with me.",
                "Rhea" => "Ha! Engaged to me, then. My House will fix whatever you break.",
                "Astra" => "Of all the alliances here, I'm glad you chose my House.",
                "Noa" => "All right, fiancé. Let's see how our Houses get along.",
                "Kaede" => "Thank you. My House welcomes you, and I will stand beside you.",
                "Iris" => "My House! Our wedding view will be the best in the tower.",
                "Vela" => "Oh, wonderful! My House has so much to show its newest member.",
                "Mireille" => "A lovely union. Save me the first dance tomorrow.",
                _ => name + " smiles. \"Come back to me.\""
            };
        }

        static string ChosenName()
        {
            var run = RunState.Instance;
            return run != null && !string.IsNullOrEmpty(run.ChosenName) ? run.ChosenName : "her";
        }

        void OnGUI()
        {
            if (!_playing)
            {
                GUI.Label(new Rect(40, 28, 420, 24), "Pairing Lounge");
                GUI.Label(new Rect(40, 52, 520, 24), "The top of the tower. Tomorrow is the wedding.");
                return;
            }
            if (_sweet && _time >= 0.5f && _time <= 4.5f)
                GUI.Label(new Rect(24, 24, 520, 24), "Engaged to " + ChosenName() + " of House " + ChosenName());
            if (string.IsNullOrEmpty(_line))
                return;
            GUI.Label(new Rect(40, Screen.height - 80, Screen.width - 80, 40), _line + "    Skip");
        }
    }
}
