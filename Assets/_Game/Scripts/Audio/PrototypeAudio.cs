using Game.Bosses;
using Game.Combat;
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
        readonly System.Collections.Generic.Dictionary<Transform, TelegraphKind> _telegraphs = new System.Collections.Generic.Dictionary<Transform, TelegraphKind>();
        int _parryIndex;
        int _whiteIndex;
        int _redIndex;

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
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            _source.dopplerLevel = 0f;
        }

        void OnEnable()
        {
            ParryResolver.OnParryResolved += HandleParry;
            DeathblowFeedback.OnDeathblowImpact += HandleDeathblowImpact;
            KatanaCombatController.DeathblowStarted += HandleDeathblowStarted;
            ThirdPersonPlayerController.Respawned += HandleRespawned;
        }

        void Start()
        {
            Play(_bank != null ? _bank.checkpoint : null, 1f, 1f);
        }

        void OnDisable()
        {
            ParryResolver.OnParryResolved -= HandleParry;
            DeathblowFeedback.OnDeathblowImpact -= HandleDeathblowImpact;
            KatanaCombatController.DeathblowStarted -= HandleDeathblowStarted;
            ThirdPersonPlayerController.Respawned -= HandleRespawned;
        }

        void Update()
        {
            var boss = FindAnyObjectByType<DuelistBossController>();
            if (boss != null)
                WatchTelegraph(boss.transform, boss.CurrentTelegraph, boss.CurrentHitId);

            foreach (var dummy in FindObjectsByType<TestDummyEnemy>())
                WatchTelegraph(dummy.transform, dummy.CurrentTelegraph, null);

            foreach (var robot in FindObjectsByType<SquadRobot>())
                WatchTelegraph(robot.transform, robot.CurrentTelegraph, null);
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
                    Play(Pick(_bank.guardBlock), 1f, 0.9f);
                    break;
                case ContactResult.Hit:
                    Play(Pick(_bank.playerDamage), 1f, 0.96f);
                    break;
            }
        }

        void HandleDeathblowImpact(int segment, bool isFinal)
        {
            if (_bank == null)
                return;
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

            if (telegraph == TelegraphKind.RedUnparryable)
            {
                Play(Next(_bank.telegraphRed, ref _redIndex), 1f, 1f);
                return;
            }

            bool delayed = hitId == "blade_3" || hitId == "thrust_5" || hitId == "delayed_cut";
            Play(delayed ? _bank.telegraphWhiteLong : Next(_bank.telegraphWhite, ref _whiteIndex), 1f, 1f);
        }

        AudioClip Pick(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
                return null;
            _parryIndex = (_parryIndex + 1) % clips.Length;
            return clips[_parryIndex];
        }

        static AudioClip Next(AudioClip[] clips, ref int index)
        {
            if (clips == null || clips.Length == 0)
                return null;
            var clip = clips[index % clips.Length];
            index++;
            return clip;
        }

        void Play(AudioClip clip, float pitch, float volume)
        {
            if (clip == null || _source == null)
                return;
            _source.pitch = pitch;
            _source.PlayOneShot(clip, volume);
        }
    }
}
