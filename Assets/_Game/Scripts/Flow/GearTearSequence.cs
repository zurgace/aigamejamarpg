using Game.Combat;
using Game.Data;
using Game.Greybox;
using Game.Player;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// Shared 2.5 s gear-tear after a sector boss final deathblow.
    /// Camera stays on the astral hand and the signature gear. The boss stays in the plug suit.
    /// </summary>
    public class GearTearSequence : MonoBehaviour
    {
        public static bool IsPlaying { get; private set; }

        string _bossId;
        string _gearId;
        string _sectorId;
        string _nextScene;
        int _scrap;
        string _scrapSlot;
        GirlData _girl;
        Transform _boss;
        Transform _gear;
        float _time;
        bool _started;
        bool _torn;
        bool _acquired;
        bool _ended;
        string _subtitle = "";
        Camera _camera;
        Vector3 _cameraPos;
        Quaternion _cameraRot;
        bool _cameraSaved;
        bool _blending;
        float _blend;

        public static GearTearSequence Ensure()
        {
            var existing = FindAnyObjectByType<GearTearSequence>();
            if (existing != null)
                return existing;
            return new GameObject("GearTearSequence").AddComponent<GearTearSequence>();
        }

        public void Begin(string sectorId, string bossId, GirlData girl, Transform boss, int scrap, string scrapSlot, string nextScene)
        {
            if (_started || _ended)
                return;
            _started = true;
            IsPlaying = true;
            _sectorId = sectorId;
            _bossId = string.IsNullOrEmpty(bossId) ? sectorId : bossId;
            _girl = girl;
            _gearId = girl != null && !string.IsNullOrEmpty(girl.gearId) ? girl.gearId : sectorId + "_gear";
            _boss = boss;
            _scrap = scrap;
            _scrapSlot = scrapSlot;
            _nextScene = nextScene;
            _time = 0f;
            RunState.Ensure().BeginGearTear(sectorId, _bossId, _gearId, scrap, scrapSlot, nextScene);
            EnsureGear();
            LockPlayer(true);
            SetBeatInvulnerable(true);
            SaveCamera();
            CombatEvents.RaiseBossGearTearStarted(_bossId, _gearId);
        }

        void Update()
        {
            if (!_started || _ended || PauseMenu.IsPaused)
                return;

            if (_blending)
            {
                TickBlend();
                return;
            }

            _time += Time.unscaledDeltaTime;
            FrameCamera();

            if (_time >= 0.90f && !_torn)
                Tear();
            if (_time >= 1.00f && _girl != null && !string.IsNullOrEmpty(_girl.gearTearReaction))
                _subtitle = _girl.displayName + ": " + _girl.gearTearReaction;
            if (_time >= 1.30f && !_acquired)
                Acquire(true);
            if (_time >= 1.80f && _girl != null)
                _subtitle = _girl.displayName + ": " + Banter.Format(_girl.defeat);

            var run = RunState.Instance;
            bool canSkip = run != null && run.SeenGearTear(_bossId) && _time >= 0.50f;
            if (canSkip && SkipPressed())
            {
                Finish(true);
                return;
            }

            if (_time >= 2.50f)
                Finish(false);
        }

        void Tear()
        {
            _torn = true;
            CombatEvents.RaiseBossGearTear(_bossId, _gearId);
            ApplyStripped();
            CombatEvents.RaiseBossStrippedState(_bossId, true);
            RunState.Ensure().MarkGearStripped(_bossId);
            Vector3 source = _gear != null ? _gear.position : (_boss != null ? _boss.position : Vector3.zero);
            ScrapIntake.Play(_gearId, 1, ScrapIntakeKind.BossGear, source);
            if (_gear != null)
                _gear.gameObject.SetActive(false);
        }

        void Acquire(bool playIntake)
        {
            _acquired = true;
            var run = RunState.Ensure();
            run.ClaimGear(_gearId);
            run.GrantRefinementCharge(_bossId);
            if (_sectorId == "sector1")
            {
                run.UnlockSector1Blueprint();
                run.UnlockDoubleJump();
            }
            if (_sectorId == "sector2")
            {
                run.UnlockAcrobatics();
                string girlId = _girl != null ? _girl.id : _bossId;
                CombatEvents.RaiseAbilityAcquired("WallRun", girlId, 2);
                CombatEvents.RaiseAbilityAcquired("WallJump", girlId, 2);
                CombatEvents.RaiseAbilityAcquired("CliffDiveSelfCatch", girlId, 2);
                string signature = girlId == "G2" ? "FoundryPiston" : girlId == "G4" ? "CatchlineDraw" : "WheelstepRhythm";
                CombatEvents.RaiseAbilityAcquired(signature, girlId, 2);
                run.GrantSignature(signature);
            }
            if (_sectorId == "sector1")
            {
                string girlId = _girl != null ? _girl.id : _bossId;
                CombatEvents.RaiseAbilityAcquired("DoubleJump", girlId, 1);
                string signature = girlId == "G5" ? "FoldstepDraw" : girlId == "G8" ? "SecondStep" : "CommandSweep";
                CombatEvents.RaiseAbilityAcquired(signature, girlId, 1);
                run.GrantSignature(signature);
            }
            if (_sectorId == "sector3")
            {
                string girlId = _girl != null ? _girl.id : _bossId;
                string signature = girlId == "G7" ? "FieldPrism" : "PocketAstrolabe";
                CombatEvents.RaiseAbilityAcquired(signature, girlId, 3);
                run.GrantSignature(signature);
            }
            if (_sectorId == "sector4")
            {
                string girlId = _girl != null ? _girl.id : _bossId;
                CombatEvents.RaiseAbilityAcquired("LanternExchange", girlId, 4);
                if (string.IsNullOrEmpty(run.SignatureAbility))
                    run.GrantSignature("LanternExchange");
                else
                    run.StoreSignature("LanternExchange");
            }
            run.MarkSectorDefeated(_sectorId);
            if (run.CreditScrap(_scrapSlot, _scrap) && playIntake)
            {
                Vector3 source = _boss != null ? _boss.position : Vector3.zero;
                ScrapIntake.Play(_scrapSlot, _scrap, ScrapIntakeKind.Enemy, source);
            }
            CombatEvents.RaiseBossGearAcquired(_bossId, _gearId);
            CombatEvents.RaiseBossRewardsGranted(_bossId, _scrap);
        }

        void Finish(bool skipped)
        {
            if (_ended || _blending)
                return;
            if (!_torn)
                Tear();
            if (!_acquired)
                Acquire(!skipped);
            var run = RunState.Ensure();
            run.MarkGearTearSeen(_bossId);
            CombatEvents.RaiseBossGearTearEnded(_bossId, skipped);
            _blending = true;
            _blend = 0f;
            var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (rig != null)
                rig.enabled = true;
        }

        void TickBlend()
        {
            _blend += Time.unscaledDeltaTime;
            if (_camera != null && _cameraSaved)
            {
                float u = Mathf.Clamp01(_blend / 0.5f);
                _camera.transform.position = Vector3.Lerp(_camera.transform.position, _cameraPos, u);
                _camera.transform.rotation = Quaternion.Slerp(_camera.transform.rotation, _cameraRot, u);
            }
            if (_blend < 0.5f)
                return;
            _ended = true;
            IsPlaying = false;
            RestoreCamera();
            SetBeatInvulnerable(false);
            LockPlayer(false);
            RunState.Ensure().ClearPendingGearTear();
            if (!string.IsNullOrEmpty(_nextScene))
                GameFlow.Load(_nextScene);
        }

        public void RecoverAndAdvance()
        {
            if (_ended || _started)
                return;
            var run = RunState.Ensure();
            if (string.IsNullOrEmpty(run.PendingGearTearSector))
                return;
            _started = true;
            IsPlaying = true;
            _sectorId = run.PendingGearTearSector;
            _bossId = string.IsNullOrEmpty(run.PendingGearTearBossId) ? _sectorId : run.PendingGearTearBossId;
            _gearId = string.IsNullOrEmpty(run.PendingGearTearId) ? _sectorId + "_gear" : run.PendingGearTearId;
            _scrap = run.PendingGearTearScrap;
            _scrapSlot = run.PendingGearTearScrapSlot;
            _nextScene = run.PendingGearTearScene;
            if (_sectorId == "sector1" && _nextScene == GameFlow.Sector3Scene)
                _nextScene = GameFlow.Sector2Scene;
            _girl = run.FindGirl(_bossId);
            if (!_torn)
                Tear();
            Acquire(false);
            Finish(true);
        }

        void EnsureGear()
        {
            if (_boss == null)
                return;
            var existing = _boss.Find("SignatureGear");
            if (existing != null)
            {
                _gear = existing;
                return;
            }
            var housing = Game.Bosses.MiyakoVisual.FindHousing(_boss);
            if (housing != null)
            {
                _gear = housing;
                return;
            }
            var gear = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gear.name = "SignatureGear";
            gear.transform.SetParent(_boss, false);
            gear.transform.localPosition = new Vector3(0.45f, 0.35f, 0.35f);
            gear.transform.localScale = new Vector3(0.35f, 0.18f, 0.7f);
            Destroy(gear.GetComponent<Collider>());
            GreyboxPlay.Tint(gear, _girl != null ? _girl.paletteAccent : Color.gray);
            _gear = gear.transform;
        }

        void ApplyStripped()
        {
            if (_boss == null)
                return;
            var renderer = _boss.GetComponent<Renderer>();
            if (renderer != null)
                GreyboxPlay.Tint(renderer.gameObject, _girl != null ? _girl.plugSuitColor : new Color(0.18f, 0.20f, 0.24f));
        }

        void FrameCamera()
        {
            if (_camera == null)
                _camera = Camera.main;
            if (_camera == null)
                return;
            var look = FindAnyObjectByType<HeroLook>();
            Vector3 hand = look != null && look.LeftPalm != null ? look.LeftPalm.position : transform.position;
            Vector3 gear = _gear != null ? _gear.position : hand + Vector3.forward;
            Vector3 focus = (hand + gear) * 0.5f;
            _camera.transform.position = focus + new Vector3(0.6f, 0.35f, -1.4f);
            _camera.transform.LookAt(focus);
        }

        void SaveCamera()
        {
            _camera = Camera.main;
            if (_camera == null)
                return;
            _cameraPos = _camera.transform.position;
            _cameraRot = _camera.transform.rotation;
            _cameraSaved = true;
            var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (rig != null)
                rig.enabled = false;
        }

        void RestoreCamera()
        {
            var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (rig != null)
                rig.enabled = true;
            if (_camera != null && _cameraSaved)
            {
                _camera.transform.position = _cameraPos;
                _camera.transform.rotation = _cameraRot;
            }
        }

        static void SetBeatInvulnerable(bool locked)
        {
            var vitals = FindAnyObjectByType<PlayerVitals>();
            vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.GearTear, locked);
        }

        static void LockPlayer(bool locked)
        {
            foreach (var reader in FindObjectsByType<Game.Input.GameInputReader>())
                reader.SetGameplayEnabled(!locked);
        }

        static bool SkipPressed()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame && !keyboard.escapeKey.wasPressedThisFrame)
                return true;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            return pad != null && pad.buttonSouth.wasPressedThisFrame;
        }

        void OnGUI()
        {
            if (!_started || _ended || string.IsNullOrEmpty(_subtitle))
                return;
            GUI.Label(new Rect(40f, Screen.height - 80f, Screen.width - 80f, 40f), _subtitle);
        }

        void OnDestroy()
        {
            IsPlaying = false;
        }
    }
}
