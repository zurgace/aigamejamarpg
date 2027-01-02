using Game.Bosses;
using Game.Combat;
using Game.Data;
using Game.Enemies;
using Game.Player;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Audio
{
    /// <summary>
    /// Plays existing clips from hooks that already exist. Contact sounds use only OnParryResolved.
    /// </summary>
    public class PrototypeAudio : MonoBehaviour
    {
        AudioClipBank _bank;
        AudioSource _source;
        AudioSource _chargeSource;
        AudioSource _cloakLoop;
        readonly AudioSource[] _pool = new AudioSource[8];
        int _poolIndex;
        readonly System.Collections.Generic.Dictionary<Transform, TelegraphKind> _telegraphs = new System.Collections.Generic.Dictionary<Transform, TelegraphKind>();
        readonly System.Collections.Generic.Dictionary<Transform, RobotState> _robotStates = new System.Collections.Generic.Dictionary<Transform, RobotState>();
        int _parryIndex;
        int _whiteIndex;
        int _redIndex;
        int _scrapeIndex;
        int _swingIndex;
        int _glaiveIndex;
        int _shotIndex;
        bool _playerWasBroken;
        AudioSource _growthSource;
        AudioSource _slowMoSource;
        AudioSource _shockwaveLoop;
        AudioSource _ringLoop;
        int _passIndex;
        AudioSource _irisRingLoop;
        AudioSource _diveWhoosh;
        int _irisThrowIndex;
        int _irisCatchIndex;
        int _wallStepIndex;
        int _kaedeDrawIndex;
        int _kaedeSheathIndex;
        readonly AudioSource[] _katanaLayers = new AudioSource[4];
        readonly AudioSource[] _rumbleSources = new AudioSource[2];
        static AudioClip[] _rumbleClips;
        int _rumbleIndex;
        float _rumbleAt = -1f;
        float _rumbleLevel;
        int _katanaCombo;
        float _katanaComboUntil;
        int _lastTransient = -1;
        int _lastClang = -1;
        int _lastCrunch = -1;
        int _scrapIndex;
        int _scrapStep;
        float _scrapUntil;
        float _playerHp = -1f;
        bool _gearTearSkipped;
        AudioSource _stingerSource;
        AudioMixerGroup _stingers;
        bool _nameplateWasVisible;
        AudioSource _shutdownSource;
        AudioSource _heptarchCoreLoop;
        AudioSource _heptarchExposedLoop;
        int _heptarchPhaseSeen;
        bool _heptarchBrokenSeen;
        bool _heptarchCoreSeen;
        bool _heptarchDeadSeen;
        int _heptarchCoreHitIndex;
        float _stingerDelay = -1f;
        float _stingerOffset;
        AudioClip _pendingStinger;

        public static void Ensure()
        {
            if (FindAnyObjectByType<PrototypeAudio>() != null)
                return;
            var go = new GameObject("PrototypeAudio");
            go.AddComponent<PrototypeAudio>();
        }

        void Awake()
        {
            _bank = Resources.Load<AudioClipBank>("Audio/AudioClipBank");
            _source = CreateSource(false);
            _chargeSource = CreateSource(false);
            _cloakLoop = CreateSource(true);
            _growthSource = CreateSource(false);
            _slowMoSource = CreateSource(false);
            _shockwaveLoop = CreateSource(true);
            _ringLoop = CreateSource(true);
            _irisRingLoop = CreateSource(true);
            _diveWhoosh = CreateSource(false);
            for (int i = 0; i < _katanaLayers.Length; i++)
                _katanaLayers[i] = CreateSource(false);
            for (int i = 0; i < _pool.Length; i++)
                _pool[i] = CreateSource(false);
            for (int i = 0; i < _rumbleSources.Length; i++)
                _rumbleSources[i] = CreateSource(false);
            EnsureRumbleClips();
            _stingerSource = CreateSource(false);
            _shutdownSource = CreateSource(false);
            _heptarchCoreLoop = CreateSource(true);
            _heptarchExposedLoop = CreateSource(true);
            var mixer = Resources.Load<AudioMixer>("Audio/GameAudio");
            if (mixer != null)
            {
                var groups = mixer.FindMatchingGroups(string.Empty);
                AudioMixerGroup sfx = null;
                if (groups != null)
                {
                    foreach (var group in groups)
                    {
                        if (group != null && group.name == "SFX")
                            sfx = group;
                        if (group != null && group.name == "Stingers")
                            _stingers = group;
                    }
                }
                if (sfx != null)
                {
                    for (int i = 0; i < _pool.Length; i++)
                        _pool[i].outputAudioMixerGroup = sfx;
                    _shutdownSource.outputAudioMixerGroup = sfx;
                    for (int i = 0; i < _rumbleSources.Length; i++)
                        _rumbleSources[i].outputAudioMixerGroup = sfx;
                }
            }
            if (_stingers != null)
                _stingerSource.outputAudioMixerGroup = _stingers;
        }

        AudioSource CreateSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.dopplerLevel = 0f;
            return source;
        }

        void OnEnable()
        {
            ParryResolver.OnParryResolved += HandleParry;
            CombatEvents.OnEnemyAttackStarted += HandleEnemyAttackStarted;
            CombatEvents.OnEnemyAttackActive += HandleEnemyAttackActive;
            CombatEvents.OnPlayerAttackResolved += HandlePlayerAttack;
            HitFeedback.OnHit += HandleHitRumble;
            CombatEvents.OnEnemyCloakChanged += HandleCloakChanged;
            DeathblowFeedback.OnDeathblowImpact += HandleDeathblowImpact;
            KatanaCombatController.DeathblowStarted += HandleDeathblowStarted;
            ThirdPersonPlayerController.Respawned += HandleRespawned;
            CombatEvents.OnTitanGrowthStarted += HandleTitanGrowthStarted;
            CombatEvents.OnTitanCoreAbsorbed += HandleTitanCoreAbsorbed;
            CombatEvents.OnTitanGrowthEnded += HandleTitanGrowthEnded;
            CombatEvents.OnGiantPunchWindupStarted += HandleGiantPunchWindup;
            CombatEvents.OnGiantPunchSlowMoStarted += HandleGiantPunchSlowMo;
            CombatEvents.OnTitanGauntletLanded += HandleGauntletLanded;
            CombatEvents.OnEnergyRingWarning += HandleRingWarning;
            CombatEvents.OnEnergyRingActivated += HandleRingActivated;
            CombatEvents.OnEnergyRingDeactivated += HandleRingDeactivated;
            CombatEvents.OnEnergyRingPassBy += HandleRingPassBy;
            CombatEvents.OnIrisStateChanged += HandleIrisState;
            CombatEvents.OnKaedeAudio += HandleKaedeAudio;
            CombatEvents.Anim_WallRunStep += HandleWallRunStep;
            CombatEvents.OnCliffDiveStarted += HandleCliffDive;
            CombatEvents.OnSelfCatch += HandleSelfCatch;
            CombatEvents.OnSelfCatchLanded += HandleSelfCatchLanded;
            CombatEvents.OnBossGearTearStarted += HandleGearTearStarted;
            CombatEvents.OnBossGearTear += HandleGearTear;
            CombatEvents.OnBossGearAcquired += HandleGearAcquired;
            CombatEvents.OnBossGearTearEnded += HandleGearTearEnded;
            CombatEvents.OnScrapIntake += HandleScrapIntake;
            KatanaCombatController.AttackWhiffed += HandleAttackWhiffed;
        }

        void Start()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (scene == Game.Flow.GameFlow.TitleScene || scene == Game.Flow.GameFlow.OpeningScene)
                return;
            Play(_bank != null ? _bank.checkpoint : null, 1f, 1f);
        }

        void OnDisable()
        {
            ParryResolver.OnParryResolved -= HandleParry;
            CombatEvents.OnEnemyAttackStarted -= HandleEnemyAttackStarted;
            CombatEvents.OnEnemyAttackActive -= HandleEnemyAttackActive;
            CombatEvents.OnPlayerAttackResolved -= HandlePlayerAttack;
            HitFeedback.OnHit -= HandleHitRumble;
            CombatEvents.OnEnemyCloakChanged -= HandleCloakChanged;
            DeathblowFeedback.OnDeathblowImpact -= HandleDeathblowImpact;
            KatanaCombatController.DeathblowStarted -= HandleDeathblowStarted;
            ThirdPersonPlayerController.Respawned -= HandleRespawned;
            CombatEvents.OnTitanGrowthStarted -= HandleTitanGrowthStarted;
            CombatEvents.OnTitanCoreAbsorbed -= HandleTitanCoreAbsorbed;
            CombatEvents.OnTitanGrowthEnded -= HandleTitanGrowthEnded;
            CombatEvents.OnGiantPunchWindupStarted -= HandleGiantPunchWindup;
            CombatEvents.OnGiantPunchSlowMoStarted -= HandleGiantPunchSlowMo;
            CombatEvents.OnTitanGauntletLanded -= HandleGauntletLanded;
            CombatEvents.OnEnergyRingWarning -= HandleRingWarning;
            CombatEvents.OnEnergyRingActivated -= HandleRingActivated;
            CombatEvents.OnEnergyRingDeactivated -= HandleRingDeactivated;
            CombatEvents.OnEnergyRingPassBy -= HandleRingPassBy;
            CombatEvents.OnIrisStateChanged -= HandleIrisState;
            CombatEvents.OnKaedeAudio -= HandleKaedeAudio;
            CombatEvents.Anim_WallRunStep -= HandleWallRunStep;
            CombatEvents.OnCliffDiveStarted -= HandleCliffDive;
            CombatEvents.OnSelfCatch -= HandleSelfCatch;
            CombatEvents.OnSelfCatchLanded -= HandleSelfCatchLanded;
            CombatEvents.OnBossGearTearStarted -= HandleGearTearStarted;
            CombatEvents.OnBossGearTear -= HandleGearTear;
            CombatEvents.OnBossGearAcquired -= HandleGearAcquired;
            CombatEvents.OnBossGearTearEnded -= HandleGearTearEnded;
            CombatEvents.OnScrapIntake -= HandleScrapIntake;
            KatanaCombatController.AttackWhiffed -= HandleAttackWhiffed;
            StopSet7Loops();
            StopTraversalLoops();
        }

        void Update()
        {
            bool anyCloaked = false;
            bool anyGunnerCharging = false;
            foreach (var robot in FindObjectsByType<SquadRobot>())
                WatchRobot(robot, ref anyCloaked, ref anyGunnerCharging);

            if (!anyCloaked && _cloakLoop.isPlaying)
                _cloakLoop.Stop();
            if (!anyGunnerCharging && _chargeSource.isPlaying)
                _chargeSource.Stop();

            var vitals = FindAnyObjectByType<PlayerVitals>();
            bool broken = vitals != null && vitals.IsStaggered;
            if (broken && !_playerWasBroken)
                Play(_bank != null ? _bank.playerPostureBreak : null, 1f, 1f);
            _playerWasBroken = broken;
            if (vitals != null)
            {
                if (_playerHp >= 0f && vitals.Hp < _playerHp - 0.01f)
                    ResetKatanaCombo();
                _playerHp = vitals.Hp;
            }
            TickHeptarchAudio();
            if (_katanaCombo > 0 && Time.unscaledTime > _katanaComboUntil)
                ResetKatanaCombo();
            if (_stingerDelay >= 0f)
            {
                _stingerDelay -= Time.unscaledDeltaTime;
                if (_stingerDelay <= 0f)
                {
                    PlayStingerFrom(_pendingStinger, 1f, _stingerOffset);
                    _stingerDelay = -1f;
                    _pendingStinger = null;
                }
            }

            bool visible = false;
            var bosses = Game.Combat.CombatRegistry.BossHuds;
            for (int i = 0; i < bosses.Count; i++)
            {
                var boss = bosses[i];
                if (Game.Combat.CombatRegistry.IsLive(boss) && boss.NameplateVisible)
                {
                    visible = true;
                    break;
                }
            }
            if (visible && !_nameplateWasVisible)
                PlayStinger(_bank != null ? _bank.nameplateSlam : null, 1f);
            _nameplateWasVisible = visible;
        }

        void HandleParry(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            if (_bank == null)
                return;

            var conductor = attacker != null ? attacker.GetComponent<ConductorBossController>() : null;
            if (conductor != null && (conductor.CurrentMoveId == "punch" || conductor.CurrentMoveId == "double" || conductor.SpectacleActive || result == ContactResult.Perfect && _slowMoSource != null && _slowMoSource.isPlaying))
            {
                if (_slowMoSource != null)
                    _slowMoSource.Stop();
                if (result == ContactResult.Perfect)
                {
                    Play(_bank.titanSpectacleParry, 1f, 1f);
                    return;
                }
                if (result == ContactResult.Hit)
                {
                    Play(_bank.titanPunchHit, 1f, 1f);
                    return;
                }
            }
            if (conductor != null && conductor.CurrentMoveId == "flick" && result == ContactResult.Hit)
            {
                Play(_bank.titanShockwaveImpact, 1f, 1f);
                return;
            }

            var reflect = ReflectionClip(attacker, result);
            if (reflect != null)
            {
                Play(reflect, 0.95f, 1f);
                return;
            }

            var heptarchHit = HeptarchHitClip(attacker, result);
            if (heptarchHit != null)
            {
                Play(heptarchHit, 0.95f, 1f);
                return;
            }

            switch (result)
            {
                case ContactResult.Perfect:
                    Play(Pick(_bank.perfectParry), 1.015f, 0.985f);
                    break;
                case ContactResult.Normal:
                    Play(Pick(_bank.normalParry), 0.99f, 0.875f);
                    break;
                case ContactResult.Guard:
                    var guard = HasClips(_bank.playerGuard) ? _bank.playerGuard : _bank.guardBlock;
                    Play(Pick(guard), 1f, 0.95f);
                    break;
                case ContactResult.Hit:
                    Play(HitClip(attacker), 1f, 0.96f);
                    break;
            }
        }

        AudioClip HitClip(GameObject attacker)
        {
            var robot = attacker != null ? attacker.GetComponent<SquadRobot>() : null;
            if (robot != null && robot.Data != null && robot.Data.kind == RobotKind.Striker)
            {
                if (robot.CurrentMoveId == "delayed_cut" && _bank.strikerHitDelayed != null)
                    return _bank.strikerHitDelayed;
                if (HasClips(_bank.strikerHit))
                    return Pick(_bank.strikerHit);
            }
            return Pick(_bank.playerDamage);
        }

        static void EnsureRumbleClips()
        {
            if (_rumbleClips != null && _rumbleClips[0] != null)
                return;
            int[] seeds = { 11, 23, 37 };
            _rumbleClips = new AudioClip[seeds.Length];
            for (int i = 0; i < _rumbleClips.Length; i++)
            {
                float[] samples = HitRumble.Generate(seeds[i]);
                var clip = AudioClip.Create("HitRumble" + i, samples.Length, 1, HitRumble.SampleRate, false);
                clip.SetData(samples, 0);
                _rumbleClips[i] = clip;
            }
        }

        /// <summary>Slight bass rumble under every confirmed hit.</summary>
        void HandleHitRumble(HitFeedbackCue cue)
        {
            if (_rumbleSources[0] == null)
                return;
            float level = HitRumble.LevelFor(cue);
            // One rumble for a swing that hits several targets. A stronger hit may still cut in.
            if (_rumbleAt >= 0f && Time.unscaledTime - _rumbleAt < 0.08f && level <= _rumbleLevel)
                return;
            _rumbleAt = Time.unscaledTime;
            _rumbleLevel = level;
            EnsureRumbleClips();

            // Two sources take turns, so a new rumble does not chop off the last one.
            _rumbleIndex++;
            var source = _rumbleSources[_rumbleIndex % _rumbleSources.Length];
            _rumbleSources[(_rumbleIndex + 1) % _rumbleSources.Length].volume *= 0.5f;
            source.clip = _rumbleClips[_rumbleIndex % _rumbleClips.Length];
            source.pitch = (cue.Heavy ? 0.94f : 1f) * Random.Range(0.97f, 1.03f);
            source.volume = level;
            source.Play();
        }

        void HandlePlayerAttack(PlayerAttackResult result, GameObject target, int attackId)
        {
            if (_bank == null)
                return;

            var heptarch = target != null ? target.GetComponent<HeptarchBossController>() : null;
            if (result == PlayerAttackResult.Hit && heptarch != null && heptarch.CoreExposed && HasClips(_bank.heptarchCoreHit))
            {
                Play(_bank.heptarchCoreHit[_heptarchCoreHitIndex % _bank.heptarchCoreHit.Length], 0.8f, 1f);
                _heptarchCoreHitIndex++;
                return;
            }

            if (result == PlayerAttackResult.Blocked)
            {
                ResetKatanaCombo();
                Play(Pick(_bank.enemyBlock), 1f, 0.95f);
                return;
            }

            if (result == PlayerAttackResult.Armored)
            {
                ResetKatanaCombo();
                Play(Pick(_bank.enemyArmoredHit), 1f, 0.95f);
                return;
            }

            bool robot = target != null && (target.GetComponentInParent<SquadRobot>() != null || target.GetComponentInParent<TestDummyEnemy>() != null);
            if (robot)
            {
                Play(Pick(_bank.robotEnemyHit), 1f, 0.96f);
                return;
            }

            PlayKatanaHit();
        }

        void HandleCloakChanged(GameObject enemy, CloakChange change)
        {
            if (_bank == null)
                return;
            if (change == CloakChange.Cloaking)
                Play(_bank.lancerCloakIn, 1f, 1f);
            else if (change == CloakChange.Revealing)
            {
                var robot = enemy != null ? enemy.GetComponent<SquadRobot>() : null;
                bool fromHit = robot != null && robot.RevealCausedByHit;
                Play(fromHit ? _bank.lancerCloakBreak : _bank.lancerCloakOut, 1f, 1f);
            }
            else if (change == CloakChange.ForcedReveal)
                Play(_bank.lancerCloakBreak, 1f, 1f);
        }

        void HandleEnemyAttackStarted(GameObject enemy, int attackId, TelegraphKind telegraphColor)
        {
            if (_bank == null || enemy == null)
                return;

            var boss = enemy.GetComponent<DuelistBossController>();
            var conductor = enemy.GetComponent<ConductorBossController>();
            var robot = enemy.GetComponent<SquadRobot>();
            var heptarch = enemy.GetComponent<HeptarchBossController>();
            var iris = enemy.GetComponent<IrisBossController>();
            var kaede = enemy.GetComponent<KaedeBossController>();
            string hitId = boss != null ? boss.CurrentHitId
                : robot != null ? robot.CurrentHitId
                : conductor != null ? conductor.CurrentMoveId
                : heptarch != null ? heptarch.CurrentMoveId
                : iris != null ? iris.CurrentHitId
                : kaede != null ? kaede.CurrentHitId
                : null;

            if (conductor != null)
            {
                if (hitId == "lance")
                    Play(_bank.astraLanceTell, 1f, 0.8f);
                else if (hitId == "pull")
                    Play(_bank.astraPullSuction, 1f, 0.9f);
                else if (hitId == "sweep")
                    Play(_bank.titanSweepTell, 1f, 0.85f);
                else if (hitId == "stomp")
                    Play(_bank.titanStompTell, 1f, 0.85f);
                else if (hitId == "punch" || hitId == "double")
                    Play(_bank.titanPunchWindup, 1f, 1f);
            }

            if (hitId == "sweep")
                Play(Next(_bank.lowSweepScrape, ref _scrapeIndex), 1f, 0.72f);

            if (robot != null && robot.Data != null && robot.Data.kind == RobotKind.Gunner)
                PlayCharge(robot.CurrentHitId);

            PlayHeptarchWindup(heptarch, hitId);

            if (telegraphColor == TelegraphKind.None)
                return;

            // Giant punch warnings play on OnGiantPunchSlowMoStarted, not at wind-up.
            if ((conductor != null || heptarch != null) && (hitId == "punch" || hitId == "double"))
                return;

            Play(LookupTelegraph(enemy, hitId, telegraphColor), 1f, 1f);
        }

        void HandleEnemyAttackActive(GameObject enemy, int attackId)
        {
            if (_bank == null || enemy == null)
                return;

            var heptarchActive = enemy.GetComponent<HeptarchBossController>();
            if (heptarchActive != null)
            {
                PlayHeptarchActive(heptarchActive);
                return;
            }

            var boss = enemy.GetComponent<DuelistBossController>();
            if (boss != null)
            {
                Play(Next(_bank.glaiveSwing, ref _glaiveIndex), 1f, 0.92f);
                return;
            }

            var conductor = enemy.GetComponent<ConductorBossController>();
            if (conductor != null)
            {
                PlayConductorActive(conductor);
                return;
            }

            var robot = enemy.GetComponent<SquadRobot>();
            if (robot == null || robot.Data == null)
                return;

            if (robot.Data.kind == RobotKind.Striker)
            {
                bool delayed = robot.CurrentMoveId == "delayed_cut";
                Play(delayed && _bank.strikerSwingDelayed != null ? _bank.strikerSwingDelayed : Next(_bank.strikerSwing, ref _swingIndex), 1f, 0.92f);
            }
            else if (robot.Data.kind == RobotKind.Gunner)
            {
                Play(Next(_bank.gunnerShot, ref _shotIndex), 1f, 0.95f);
            }
            else if (Game.Enemies.FodderContent.IsFodder(robot.Data.kind))
            {
                Play(Next(_bank.strikerSwing, ref _swingIndex), 1f, 0.9f);
            }
        }

        void HandleDeathblowImpact(int segment, bool isFinal)
        {
            if (_bank == null)
                return;
            if (isFinal && _bank.bossShutdown != null)
                PlayShutdown();
            else
                PlayStinger(isFinal ? _bank.deathblowFinal : _bank.deathblowStandard, 1f);
            var heptarch = FindAnyObjectByType<HeptarchBossController>();
            if (heptarch != null)
                Play(isFinal ? _bank.heptarchCoreFinal : _bank.heptarchCoreDeathblow, 0.65f, 1f);
        }

        void HandleDeathblowStarted(IDeathblowTarget target)
        {
            var boss = target as DuelistBossController;
            if (boss == null || boss.Segment >= 2 || _bank == null)
                return;
            // The file and the 2.667 s transition both measure from the deathblow press.
            _pendingStinger = _bank.phaseTransitionStinger;
            _stingerDelay = 0f;
            _stingerOffset = 0f;
        }

        void HandleRespawned()
        {
            StopTraversalLoops();
            ResetKatanaCombo();
            Play(_bank != null ? _bank.respawn : null, 1f, 1f);
            StopSet7Loops();
        }

        void PlayConductorActive(ConductorBossController conductor)
        {
            if (_bank == null || conductor == null)
                return;
            switch (conductor.CurrentMoveId)
            {
                case "bolts":
                    if (HasClips(_bank.astraBoltLaunch))
                    {
                        int index = Mathf.Clamp(conductor.BoltIndex - 1, 0, _bank.astraBoltLaunch.Length - 1);
                        Play(_bank.astraBoltLaunch[index], 1f, 1f);
                    }
                    break;
                case "lance":
                    Play(_bank.astraLanceLaunch, 1f, 1f);
                    break;
                case "pull":
                    Play(_bank.astraPullRelease, 1f, 1f);
                    break;
                case "sweep":
                    Play(_bank.titanPalmSweep, 1f, 1f);
                    break;
                case "stomp":
                    Play(_bank.titanStomp, 1f, 1f);
                    break;
                case "flick":
                    Play(_bank.titanFlickLaunch, 1f, 1f);
                    if (_bank.titanShockwaveTravelLoop != null)
                    {
                        _shockwaveLoop.clip = _bank.titanShockwaveTravelLoop;
                        _shockwaveLoop.volume = 0.75f;
                        _shockwaveLoop.Play();
                    }
                    break;
            }
        }

        void HandleTitanGrowthStarted(GameObject boss, int fromPhase, int toPhase)
        {
            if (_bank == null)
                return;
            _growthSource.clip = toPhase >= 3 ? _bank.titanGrowthP3 : _bank.titanGrowthP2;
            _growthSource.volume = 1f;
            _growthSource.Play();
        }

        void HandleTitanCoreAbsorbed(GameObject boss)
        {
            Play(_bank != null ? _bank.titanCoreAbsorb : null, 1f, 1f);
        }

        void HandleTitanGrowthEnded(GameObject boss, int phase)
        {
            if (_growthSource != null && _growthSource.isPlaying)
                _growthSource.Stop();
            Play(_bank != null ? _bank.titanGrowthSettle : null, 1f, 0.85f);
        }

        void HandleGiantPunchWindup(GameObject boss, int attackId)
        {
            // Wind-up audio already plays from OnEnemyAttackStarted.
        }

        void HandleGiantPunchSlowMo(GameObject boss, int attackId)
        {
            if (_bank == null)
                return;
            Play(_bank.telegraphWhiteGiantPunch != null ? _bank.telegraphWhiteGiantPunch : Next(_bank.telegraphWhite, ref _whiteIndex), 1f, 1f);
            if (_bank.titanPunchSlowMo != null)
            {
                _slowMoSource.clip = _bank.titanPunchSlowMo;
                _slowMoSource.volume = 0.9f;
                _slowMoSource.Play();
            }
        }

        void HandleGauntletLanded(GameObject boss, bool forced)
        {
            PlayStinger(_bank != null ? _bank.deathblowStandard : null, 0.7f);
        }

        void HandleRingWarning(string ringId)
        {
            if (_bank != null && _bank.telegraphRedShockwave != null)
                Play(_bank.telegraphRedShockwave, 1f, 1f);
            else
                Play(_bank != null ? _bank.energyRingWarning : null, 1f, 0.85f);
        }

        void HandleRingActivated(string ringId)
        {
            Play(_bank != null ? _bank.energyRingSpawn : null, 1f, 0.9f);
            if (_bank != null && _bank.energyRingActiveLoop != null)
            {
                _ringLoop.clip = _bank.energyRingActiveLoop;
                _ringLoop.volume = 0.75f;
                _ringLoop.Play();
            }
        }

        void HandleRingDeactivated(string ringId)
        {
            if (_ringLoop != null && _ringLoop.isPlaying)
                _ringLoop.Stop();
        }

        void HandleRingPassBy(string ringId)
        {
            if (_bank == null || !HasClips(_bank.energyRingPassBy))
                return;
            Play(Next(_bank.energyRingPassBy, ref _passIndex), 1f, 0.85f);
        }

        void StopSet7Loops()
        {
            if (_growthSource != null) _growthSource.Stop();
            if (_slowMoSource != null) _slowMoSource.Stop();
            if (_shockwaveLoop != null) _shockwaveLoop.Stop();
            if (_ringLoop != null) _ringLoop.Stop();
        }

        void StopTraversalLoops()
        {
            if (_irisRingLoop != null) _irisRingLoop.Stop();
            if (_diveWhoosh != null) _diveWhoosh.Stop();
        }

        void HandleIrisState(GameObject boss, string state)
        {
            if (_bank == null || string.IsNullOrEmpty(state))
                return;
            if (state == "RingThrow")
            {
                Play(Next(_bank.irisRingThrow, ref _irisThrowIndex), 1f, 0.9f);
                if (_bank.irisRingWhirLoop != null && _irisRingLoop != null)
                {
                    _irisRingLoop.clip = _bank.irisRingWhirLoop;
                    _irisRingLoop.volume = 0.7f;
                    _irisRingLoop.pitch = 1f;
                    _irisRingLoop.Play();
                }
            }
            else if (state == "RingReturn")
                Play(_bank.irisRingReturnFlutter, 1f, 0.8f);
            else if (state == "RingCatch")
            {
                Play(Next(_bank.irisRingCatch, ref _irisCatchIndex), 1f, 0.8f);
                if (_irisRingLoop != null) _irisRingLoop.Stop();
            }
            else if (state == "RingStop")
            {
                if (_irisRingLoop != null) _irisRingLoop.Stop();
            }
            else if (state == "TrapArm")
                Play(_bank.irisRingTrapArm, 1f, 0.7f);
            else if (state == "TrapTrigger")
                Play(_bank.irisRingTrapTrigger, 1f, 0.95f);
            else if (state == "Dive")
                Play(_bank.irisThrusterDive, 1f, 0.85f);
            else if (state == "Grounded")
                Play(_bank.irisThrusterDiveLand, 1f, 1f);
            else if (state == "WallContact")
                Play(_bank.irisWallKick, 1f, 0.4f);
            else if (state == "WallKick")
                Play(_bank.irisWallKick, 1f, 0.9f);
            else if (state.StartsWith("CartwheelSwing") && _bank.irisCartwheelSwing != null)
            {
                int index = state[state.Length - 1] - '1';
                if (index >= 0 && index < _bank.irisCartwheelSwing.Length)
                    Play(_bank.irisCartwheelSwing[index], 1f, 0.85f);
            }
            else if (state.StartsWith("CartwheelHit") && _bank.irisCartwheelHit != null)
            {
                int index = state[state.Length - 1] - '1';
                if (index >= 0 && index < _bank.irisCartwheelHit.Length)
                    Play(_bank.irisCartwheelHit[index], 1f, 0.95f);
            }
            else if (state == "Knockdown")
            {
                if (_irisRingLoop != null) _irisRingLoop.Stop();
                Play(_bank.irisKnockdown, 1f, 1f);
            }
        }

        void HandleKaedeAudio(GameObject boss, string cue)
        {
            if (_bank == null)
                return;
            if (cue == "Sheath")
                Play(Next(_bank.kaedeSheathClick, ref _kaedeSheathIndex), 1f, 0.6f);
            else if (cue == "TeleportCue")
                Play(_bank.kaedeSheathDoubleClick, 1f, 0.85f);
            else if (cue == "TeleportOut")
                Play(_bank.kaedeTeleportOut, 1f, 0.8f);
            else if (cue == "TeleportIn")
                Play(_bank.kaedeTeleportIn, 1f, 0.85f);
            else if (cue == "Draw")
                Play(Next(_bank.kaedeDraw, ref _kaedeDrawIndex), 1f, 0.9f);
            else if (cue == "DelayedSlash")
                Play(_bank.kaedeDelayedSlash, 1f, 0.95f);
        }

        void HandleWallRunStep()
        {
            Play(Next(_bank != null ? _bank.wallRunStep : null, ref _wallStepIndex), 1f, 0.62f);
        }

        void HandleCliffDive()
        {
            if (_bank == null || _bank.cliffDiveWhoosh == null || _diveWhoosh == null)
                return;
            _diveWhoosh.clip = _bank.cliffDiveWhoosh;
            _diveWhoosh.volume = 0.85f;
            _diveWhoosh.pitch = 1f;
            _diveWhoosh.Play();
        }

        void HandleSelfCatch()
        {
            if (_diveWhoosh != null) _diveWhoosh.Stop();
            Play(_bank != null ? _bank.selfCatch : null, 1f, 0.9f);
        }

        void HandleSelfCatchLanded()
        {
            Play(_bank != null ? _bank.selfCatchLanding : null, 1f, 0.85f);
        }

        void WatchTelegraph(Transform id, TelegraphKind telegraph, string hitId)
        {
            _telegraphs.TryGetValue(id, out var previous);
            if (telegraph == previous)
                return;
            _telegraphs[id] = telegraph;
            if (telegraph == TelegraphKind.None || _bank == null)
                return;

            if (hitId == "sweep")
                Play(Next(_bank.lowSweepScrape, ref _scrapeIndex), 1f, 0.72f);

            var robot = id.GetComponent<SquadRobot>();
            if (robot != null && robot.Data != null && robot.Data.kind == RobotKind.Gunner)
            {
                PlayCharge(robot.CurrentHitId);
            }

            if (telegraph == TelegraphKind.RedUnparryable)
            {
                Play(Next(_bank.telegraphRed, ref _redIndex), 1f, 1f);
                return;
            }

            bool delayed = hitId == "blade_3" || hitId == "thrust_5" || hitId == "delayed_cut";
            Play(delayed ? _bank.telegraphWhiteLong : Next(_bank.telegraphWhite, ref _whiteIndex), 1f, 1f);
        }

        void WatchRobot(SquadRobot robot, ref bool anyCloaked, ref bool anyGunnerCharging)
        {
            _robotStates.TryGetValue(robot.transform, out var previous);
            if (robot.State != previous)
                _robotStates[robot.transform] = robot.State;

            if (robot.State == RobotState.Cloaked)
            {
                anyCloaked = true;
                if (_bank != null && _bank.lancerCloakLoop != null && !_cloakLoop.isPlaying)
                {
                    _cloakLoop.clip = _bank.lancerCloakLoop;
                    _cloakLoop.Play();
                }
            }

            if (robot.Data != null && robot.Data.kind == RobotKind.Gunner && robot.State == RobotState.Telegraph)
                anyGunnerCharging = true;
        }

        void PlayCharge(string hitId)
        {
            if (_bank == null)
                return;
            AudioClip clip = hitId == "twin_1" ? _bank.gunnerChargeTwin1
                : hitId == "twin_2" ? _bank.gunnerChargeTwin2
                : _bank.gunnerChargeAimed;
            if (clip == null)
                return;
            _chargeSource.Stop();
            _chargeSource.clip = clip;
            _chargeSource.pitch = 1f;
            _chargeSource.volume = 1f;
            _chargeSource.Play();
        }

        AudioClip Pick(AudioClip[] clips)
        {
            if (!HasClips(clips))
                return null;
            _parryIndex = (_parryIndex + 1) % clips.Length;
            return clips[_parryIndex];
        }

        static AudioClip Next(AudioClip[] clips, ref int index)
        {
            if (!HasClips(clips))
                return null;
            var clip = clips[index % clips.Length];
            index++;
            return clip;
        }

        static bool HasClips(AudioClip[] clips)
        {
            return clips != null && clips.Length > 0 && clips[0] != null;
        }

        void PlayStinger(AudioClip clip, float volume)
        {
            PlayStingerFrom(clip, volume, 0f);
        }

        void PlayStingerFrom(AudioClip clip, float volume, float offset)
        {
            if (clip == null || _stingerSource == null)
                return;
            _stingerSource.pitch = 1f;
            _stingerSource.volume = volume;
            _stingerSource.clip = clip;
            _stingerSource.time = Mathf.Clamp(offset, 0f, Mathf.Max(0f, clip.length - 0.01f));
            _stingerSource.Play();
        }

        void PlayShutdown()
        {
            if (_shutdownSource == null || _bank == null || _bank.bossShutdown == null)
                return;
            _shutdownSource.volume = 1f;
            _shutdownSource.clip = _bank.bossShutdown;
            _shutdownSource.Play();
        }

        void Play(AudioClip clip, float pitch, float volume)
        {
            if (clip == null || _pool[0] == null)
                return;

            AudioSource source = null;
            for (int i = 0; i < _pool.Length; i++)
            {
                int index = (_poolIndex + i) % _pool.Length;
                if (!_pool[index].isPlaying)
                {
                    source = _pool[index];
                    _poolIndex = (index + 1) % _pool.Length;
                    break;
                }
            }

            if (source == null)
            {
                source = _pool[_poolIndex];
                _poolIndex = (_poolIndex + 1) % _pool.Length;
            }

            source.pitch = pitch;
            source.clip = clip;
            source.volume = volume;
            source.Play();
        }

        void PlayKatanaHit()
        {
            var katana = FindAnyObjectByType<KatanaCombatController>();
            bool heavy = katana != null && katana.CurrentIsHeavy;
            int combo = katana != null ? Mathf.Clamp(katana.ComboIndex, 0, 2) : 0;
            if (!heavy)
            {
                _katanaCombo = combo;
                _katanaComboUntil = Time.unscaledTime + 1.2f;
            }

            float[] transientCombo = { 1f, 1.025f, 1.05f };
            float[] crunchCombo = { 1f, 1.015f, 1.03f };
            float[] subCombo = { 1f, 1.005f, 1.01f };
            float transientMul = heavy ? 0.98f : transientCombo[combo];
            float clangMul = heavy ? 0.94f : transientCombo[combo];
            float crunchMul = heavy ? 0.96f : crunchCombo[combo];
            float subMul = heavy ? 0.94f : subCombo[combo];

            bool layersReady = HasClips(_bank.katanaLayerTransient) && HasClips(_bank.katanaLayerClang)
                && HasClips(_bank.katanaLayerCrunch) && _bank.katanaLayerSub != null
                && _katanaLayers[0] != null;
            if (!layersReady)
            {
                float fallback = heavy ? 0.96f : transientCombo[combo];
                Play(Pick(_bank.katanaLayeredHit), fallback, Db(Random.Range(-1.5f, 0f)));
                return;
            }

            double start = AudioSettings.dspTime + 0.01;
            PlayLayer(_katanaLayers[0], PickNoRepeat(_bank.katanaLayerTransient, ref _lastTransient),
                Random.Range(0.96f, 1.04f) * transientMul, Db(Random.Range(-1f, 0f)), start);
            PlayLayer(_katanaLayers[1], PickNoRepeat(_bank.katanaLayerClang, ref _lastClang),
                Random.Range(0.96f, 1.04f) * clangMul, Db(Random.Range(-1.5f, 0f)), start);
            PlayLayer(_katanaLayers[2], PickNoRepeat(_bank.katanaLayerCrunch, ref _lastCrunch),
                Random.Range(0.97f, 1.03f) * crunchMul, Db(Random.Range(-1.5f, 0f)), start + 0.001);
            PlayLayer(_katanaLayers[3], _bank.katanaLayerSub,
                Random.Range(0.985f, 1.015f) * subMul, Db(Random.Range(-0.5f, 0f)), start);
        }

        static void PlayLayer(AudioSource source, AudioClip clip, float pitch, float volume, double when)
        {
            if (source == null || clip == null)
                return;
            source.clip = clip;
            source.pitch = pitch;
            source.volume = volume;
            source.PlayScheduled(when);
        }

        static AudioClip PickNoRepeat(AudioClip[] clips, ref int last)
        {
            if (!HasClips(clips))
                return null;
            int index = Random.Range(0, clips.Length);
            if (clips.Length > 1 && index == last)
                index = (index + 1) % clips.Length;
            last = index;
            return clips[index];
        }

        AudioClip ReflectionClip(GameObject attacker, ContactResult result)
        {
            if (attacker == null || _bank == null)
                return null;
            string key = StableMoveKey(attacker);
            var gunner = attacker.GetComponent<SquadRobot>();
            if (result == ContactResult.Perfect && gunner != null && gunner.Data != null && gunner.Data.kind == RobotKind.Gunner)
                return _bank.gunnerShotReflect;
            if (result == ContactResult.Perfect && gunner != null && gunner.Data != null && gunner.Data.kind == RobotKind.Spider)
                return _bank.gunnerShotReflect;
            var iris = attacker.GetComponent<IrisBossController>();
            if (iris != null && (result == ContactResult.Perfect || result == ContactResult.Normal) && (key == "I1a" || key == "I1b" || key == "I1c"))
                return _bank.irisRingReflect;
            var conductor = attacker.GetComponent<ConductorBossController>();
            if (result == ContactResult.Perfect && conductor != null)
            {
                if (key == "bolts") return _bank.astraBoltReflect;
                if (key == "lance") return conductor.Girl != null && conductor.Girl.id == "G7" ? _bank.velaPrismReflect : _bank.astraLanceReflect;
                if (key == "v1") return _bank.velaPrismReflect;
            }
            return null;
        }

        static string StableMoveKey(GameObject attacker)
        {
            var iris = attacker.GetComponent<IrisBossController>();
            if (iris != null) return iris.CurrentHitId;
            var conductor = attacker.GetComponent<ConductorBossController>();
            if (conductor != null) return conductor.CurrentMoveId;
            var robot = attacker.GetComponent<SquadRobot>();
            if (robot != null) return robot.CurrentHitId;
            var heptarch = attacker.GetComponent<HeptarchBossController>();
            if (heptarch != null) return heptarch.CurrentMoveId;
            var duel = attacker.GetComponent<DuelistBossController>();
            if (duel != null) return duel.CurrentHitId;
            return null;
        }

        AudioClip HeptarchHitClip(GameObject attacker, ContactResult result)
        {
            var heptarch = attacker != null ? attacker.GetComponent<HeptarchBossController>() : null;
            if (heptarch == null || result != ContactResult.Hit)
                return null;
            string key = heptarch.CurrentMoveId;
            if (key == "blades") return heptarch.BladeHit >= 4 ? _bank.heptarchBladeImpact4 : _bank.heptarchBladeImpact;
            if (key == "laser") return _bank.heptarchLaserImpact;
            if (key == "charge") return _bank.heptarchChargeImpact;
            if (key == "punch" || key == "double") return _bank.heptarchPunchImpact;
            return null;
        }

        void PlayHeptarchWindup(HeptarchBossController heptarch, string hitId)
        {
            if (heptarch == null || _bank == null)
                return;
            if (hitId == "blades")
            {
                int hit = heptarch.BladeHit;
                Play(hit <= 0 ? _bank.heptarchBladeWindup1 : hit >= 3 ? _bank.heptarchBladeWindup4 : _bank.heptarchBladeWindup2, 0.6f, 1f);
            }
            else if (hitId == "laser") Play(_bank.heptarchLaserWindup, 0.6f, 1f);
            else if (hitId == "charge") Play(_bank.heptarchChargeWindup, 0.6f, 1f);
            else if (hitId == "punch" || hitId == "double") Play(_bank.heptarchPunchWindup, 0.6f, 1f);
        }

        void PlayHeptarchActive(HeptarchBossController heptarch)
        {
            string key = heptarch.CurrentMoveId;
            if (key == "blades")
            {
                int hit = heptarch.BladeHit;
                Play(hit <= 1 ? _bank.heptarchBladeActive1 : hit >= 4 ? _bank.heptarchBladeActive4 : _bank.heptarchBladeActive2, 0.75f, 1f);
            }
            else if (key == "laser") Play(_bank.heptarchLaserActive, 0.75f, 1f);
            else if (key == "charge") Play(_bank.heptarchChargeActive, 0.75f, 1f);
        }

        void TickHeptarchAudio()
        {
            var heptarch = FindAnyObjectByType<HeptarchBossController>();
            if (heptarch == null || _bank == null)
                return;
            if (heptarch.FightHeld)
            {
                if (_heptarchCoreLoop != null && _heptarchCoreLoop.isPlaying)
                    _heptarchCoreLoop.Stop();
                if (_heptarchExposedLoop != null && _heptarchExposedLoop.isPlaying)
                    _heptarchExposedLoop.Stop();
                return;
            }
            if (!heptarch.FightHeld && !_heptarchCoreLoop.isPlaying && _bank.heptarchEngineCoreLoop != null && heptarch.IsAlive)
            {
                _heptarchCoreLoop.clip = _bank.heptarchEngineCoreLoop;
                _heptarchCoreLoop.volume = 0.5f;
                _heptarchCoreLoop.Play();
                Play(_bank.heptarchDoorSeal, 0.8f, 1f);
            }
            if (heptarch.IsBroken && !_heptarchBrokenSeen)
            {
                _heptarchBrokenSeen = true;
                Play(_bank.heptarchCoreKneel, 0.6f, 1f);
            }
            if (!heptarch.IsBroken)
                _heptarchBrokenSeen = false;
            if (heptarch.CoreExposed && !_heptarchCoreSeen)
            {
                _heptarchCoreSeen = true;
                Play(_bank.heptarchCoreLand, 0.8f, 1f);
                if (_bank.heptarchCoreExposedLoop != null)
                {
                    _heptarchExposedLoop.clip = _bank.heptarchCoreExposedLoop;
                    _heptarchExposedLoop.volume = 0.5f;
                    _heptarchExposedLoop.Play();
                }
            }
            if (!heptarch.CoreExposed)
            {
                _heptarchCoreSeen = false;
                if (_heptarchExposedLoop.isPlaying)
                    _heptarchExposedLoop.Stop();
            }
            if (heptarch.Phase != _heptarchPhaseSeen && heptarch.Phase > 1)
            {
                PlayStinger(heptarch.Phase == 2 ? _bank.heptarchPhase2Transition : _bank.heptarchPhase3Transition, 0.8f);
                Play(_bank.heptarchPhaseReady, 0.8f, 1f);
            }
            _heptarchPhaseSeen = heptarch.Phase;
            if (!heptarch.IsAlive && !_heptarchDeadSeen)
            {
                _heptarchDeadSeen = true;
                Play(_bank.heptarchShutdown, 0.8f, 1f);
                if (_heptarchCoreLoop.isPlaying) _heptarchCoreLoop.Stop();
            }
        }

        static float Db(float db)
        {
            return Mathf.Pow(10f, db / 20f);
        }

        void ResetKatanaCombo()
        {
            _katanaCombo = 0;
            _katanaComboUntil = 0f;
        }

        void HandleAttackWhiffed()
        {
            ResetKatanaCombo();
        }

        AudioClip LookupTelegraph(GameObject enemy, string hitId, TelegraphKind color)
        {
            AudioClip mapped = MappedTelegraph(enemy, hitId);
            if (mapped != null)
                return mapped;
            if (color == TelegraphKind.RedUnparryable)
                return Next(_bank.telegraphRed, ref _redIndex);
            bool delayed = hitId == "blade_3" || hitId == "thrust_5" || hitId == "delayed_cut" || hitId == "lance";
            return delayed && _bank.telegraphWhiteLong != null ? _bank.telegraphWhiteLong : Next(_bank.telegraphWhite, ref _whiteIndex);
        }

        AudioClip MappedTelegraph(GameObject enemy, string hitId)
        {
            if (string.IsNullOrEmpty(hitId) || _bank == null)
                return null;

            if (enemy.GetComponent<DuelistBossController>() != null)
            {
                if (hitId == "blade_1" || hitId == "blade_2") return _bank.telegraphWhiteBlade;
                if (hitId == "blade_3" || hitId == "thrust_5") return _bank.telegraphWhiteDelayed;
                if (hitId == "thrust_1" || hitId == "thrust_2" || hitId == "thrust_3" || hitId == "thrust_4") return _bank.telegraphWhiteThrust;
                if (hitId == "charge") return _bank.telegraphRedCharge;
                if (hitId == "sweep") return _bank.telegraphRedSweep;
                if (hitId == "leap") return _bank.telegraphRedLeap;
            }
            else if (enemy.GetComponent<KaedeBossController>() != null)
            {
                if (hitId == "K1") return _bank.telegraphWhiteQuickDraw;
                if (hitId == "K3") return _bank.telegraphWhiteTeleport;
                if (hitId == "K4") return _bank.telegraphRedAreaSlash;
            }
            else if (enemy.GetComponent<IrisBossController>() != null)
            {
                if (hitId == "I1a" || hitId == "I1b" || hitId == "I1c") return _bank.telegraphWhiteRing;
                if (hitId == "I2a" || hitId == "I2b" || hitId == "I2c" || hitId == "I4") return _bank.telegraphWhiteAcrobat;
                if (hitId == "I3") return _bank.telegraphRedLeap;
                if (hitId == "I5") return _bank.telegraphRedTrap;
            }
            else if (enemy.GetComponent<ConductorBossController>() != null)
            {
                if (hitId == "bolts") return _bank.telegraphWhiteProjectile;
                if (hitId == "lance") return _bank.telegraphWhiteLance;
                if (hitId == "punch" || hitId == "double") return _bank.telegraphWhiteGiantPunch;
                if (hitId == "sweep") return _bank.telegraphRedSweep;
                if (hitId == "stomp") return _bank.telegraphRedSlam;
                if (hitId == "pull") return _bank.telegraphRedGravity;
                if (hitId == "flick") return _bank.telegraphRedShockwave;
            }
            else if (enemy.GetComponent<HeptarchBossController>() != null)
            {
                // Follow-up blade warnings currently fire at impact; timing is unchanged.
                if (hitId == "blades") return _bank.telegraphWhiteBlade;
                if (hitId == "punch" || hitId == "double") return _bank.telegraphWhiteGiantPunch;
                if (hitId == "charge") return _bank.telegraphRedCharge;
                if (hitId == "laser") return _bank.telegraphRedLaser;
            }
            else
            {
                var robot = enemy.GetComponent<SquadRobot>();
                if (robot != null && robot.Data != null)
                {
                    if (robot.Data.kind == RobotKind.Striker)
                    {
                        if (hitId == "slash_1" || hitId == "slash_2") return _bank.telegraphWhiteRobotSlash;
                        if (hitId == "delayed_cut") return _bank.telegraphWhiteDelayed;
                        if (hitId == "low_sweep") return _bank.telegraphRedSweep;
                    }
                    else if (robot.Data.kind == RobotKind.Lancer)
                    {
                        if (hitId == "long_thrust") return _bank.telegraphWhiteThrust;
                        if (hitId == "lunging_stab") return _bank.telegraphRedCharge;
                        if (hitId == "spear_sweep") return _bank.telegraphRedSweep;
                    }
                    else if (robot.Data.kind == RobotKind.Gunner)
                    {
                        if (hitId == "aimed_shot" || hitId == "twin_1" || hitId == "twin_2") return _bank.telegraphWhiteProjectile;
                        if (hitId == "carbine_shove") return _bank.telegraphWhiteBrawler;
                    }
                }
            }

            return null;
        }

        void HandleGearTearStarted(string bossId, string gearId)
        {
            _gearTearSkipped = false;
            Play(_bank != null ? _bank.gearTearTension : null, 1f, 1f);
            if ((bossId == "G3" || bossId == "G7") && _shutdownSource != null && _shutdownSource.isPlaying)
                _shutdownSource.volume = 0.316f;
        }

        void HandleGearTear(string bossId, string gearId)
        {
            if (_gearTearSkipped || _bank == null)
                return;
            if ((bossId == "G4" || gearId == "gun_rig") && _bank.noaGunRigTear != null)
            {
                Play(_bank.noaGunRigTear, 1f, 1f);
                return;
            }
            bool heavy = bossId == "G2" || bossId == "G3" || bossId == "G7";
            Play(heavy && _bank.gearTearHeavy != null ? _bank.gearTearHeavy : _bank.gearTear, 1f, 1f);
        }

        void HandleGearAcquired(string bossId, string gearId)
        {
            if (_gearTearSkipped)
                return;
            Play(_bank != null ? _bank.gearRefit : null, 1f, 1f);
        }

        void HandleGearTearEnded(string bossId, bool skipped)
        {
            _gearTearSkipped = skipped;
            if (_shutdownSource != null)
                _shutdownSource.volume = 1f;
        }

        void HandleScrapIntake(string sourceId, int amount, string kind)
        {
            if (_bank == null || amount <= 0)
                return;
            if (Time.unscaledTime > _scrapUntil)
                _scrapStep = 0;
            float pitch = Mathf.Pow(2f, Mathf.Min(_scrapStep, 6) / 12f);
            _scrapStep++;
            _scrapUntil = Time.unscaledTime + 1f;

            if (kind == "BossGear")
            {
                Play(_bank.gearIntake, 1f, 1f);
                return;
            }

            if (kind == "Cache" || kind == "SquadClear" || kind == "ProgressionBonus")
            {
                Play(_bank.scrapIntakeCache, pitch, 0.95f);
                return;
            }

            Play(Next(_bank.scrapIntake, ref _scrapIndex), pitch, 0.95f);
        }
    }
}
