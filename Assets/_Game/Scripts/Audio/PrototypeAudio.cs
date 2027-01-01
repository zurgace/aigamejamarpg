using Game.Bosses;
using Game.Combat;
using Game.Data;
using Game.Enemies;
using Game.Player;
using UnityEngine;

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
            for (int i = 0; i < _pool.Length; i++)
                _pool[i] = CreateSource(false);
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
            CombatEvents.OnEnemyCloakChanged += HandleCloakChanged;
            DeathblowFeedback.OnDeathblowImpact += HandleDeathblowImpact;
            KatanaCombatController.DeathblowStarted += HandleDeathblowStarted;
            ThirdPersonPlayerController.Respawned += HandleRespawned;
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
            CombatEvents.OnEnemyCloakChanged -= HandleCloakChanged;
            DeathblowFeedback.OnDeathblowImpact -= HandleDeathblowImpact;
            KatanaCombatController.DeathblowStarted -= HandleDeathblowStarted;
            ThirdPersonPlayerController.Respawned -= HandleRespawned;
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
        }

        void HandleParry(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            if (_bank == null)
                return;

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

        void HandlePlayerAttack(PlayerAttackResult result, GameObject target, int attackId)
        {
            if (_bank == null)
                return;

            if (result == PlayerAttackResult.Blocked)
            {
                Play(Pick(_bank.enemyBlock), 1f, 0.95f);
                return;
            }

            if (result == PlayerAttackResult.Armored)
            {
                Play(Pick(_bank.enemyArmoredHit), 1f, 0.95f);
                return;
            }

            bool robot = target != null && (target.GetComponentInParent<SquadRobot>() != null || target.GetComponentInParent<TestDummyEnemy>() != null);
            Play(Pick(robot ? _bank.robotEnemyHit : _bank.katanaHit), 1f, 0.96f);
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
            var robot = enemy.GetComponent<SquadRobot>();
            string hitId = boss != null ? boss.CurrentHitId : robot != null ? robot.CurrentHitId : null;

            if (hitId == "sweep")
                Play(Next(_bank.lowSweepScrape, ref _scrapeIndex), 1f, 0.95f);

            if (robot != null && robot.Data != null && robot.Data.kind == RobotKind.Gunner)
                PlayCharge(robot.CurrentHitId);

            if (telegraphColor == TelegraphKind.RedUnparryable)
            {
                Play(Next(_bank.telegraphRed, ref _redIndex), 1f, 1f);
                return;
            }

            bool delayed = hitId == "blade_3" || hitId == "thrust_5" || hitId == "delayed_cut";
            Play(delayed ? _bank.telegraphWhiteLong : Next(_bank.telegraphWhite, ref _whiteIndex), 1f, 1f);
        }

        void HandleEnemyAttackActive(GameObject enemy, int attackId)
        {
            if (_bank == null || enemy == null)
                return;

            var boss = enemy.GetComponent<DuelistBossController>();
            if (boss != null)
            {
                Play(Next(_bank.glaiveSwing, ref _glaiveIndex), 1f, 0.92f);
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
        }

        void HandleDeathblowImpact(int segment, bool isFinal)
        {
            if (_bank == null)
                return;
            if (isFinal && _bank.bossShutdown != null)
                Play(_bank.bossShutdown, 1f, 1f);
            else
                Play(isFinal ? _bank.deathblowFinal : _bank.deathblowStandard, 1f, 1f);
        }

        void HandleDeathblowStarted(IDeathblowTarget target)
        {
            var boss = target as DuelistBossController;
            if (boss == null || boss.Segment >= 2 || _bank == null)
                return;
            Play(_bank.phaseTransitionStinger, 1f, 1f);
        }

        void HandleRespawned()
        {
            Play(_bank != null ? _bank.respawn : null, 1f, 1f);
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
                Play(Next(_bank.lowSweepScrape, ref _scrapeIndex), 1f, 0.95f);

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
    }
}
