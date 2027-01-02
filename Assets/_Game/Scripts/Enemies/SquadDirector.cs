using System.Collections.Generic;
using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Owns one Sector 1 squad: waves, the two-attacker token cap and scrap.
    /// </summary>
    public class SquadDirector : MonoBehaviour
    {
        public string SquadId { get; private set; }
        public int ScrapAwarded { get; private set; }
        public bool Cleared { get; private set; }
        public bool Active { get; private set; }
        public string Hint { get; private set; }
        public bool SuppressScrap { get; set; }
        public int ClearBonusXp = 10;
        public bool RedAttackActive
        {
            get
            {
                foreach (var director in FindObjectsByType<SquadDirector>())
                {
                    if (director != null && director.OwnsRedToken())
                        return true;
                }
                return false;
            }
        }

        public bool RangedAttackActive
        {
            get
            {
                foreach (var director in FindObjectsByType<SquadDirector>())
                {
                    if (director != null && director.OwnsRangedToken())
                        return true;
                }
                return false;
            }
        }

        /// <summary>Only one travelling fodder attack runs at a time, so crossing lanes stay readable.</summary>
        public bool TravelAttackActive
        {
            get
            {
                foreach (var director in FindObjectsByType<SquadDirector>())
                {
                    if (director == null)
                        continue;
                    foreach (var robot in director._robots)
                    {
                        if (robot != null && robot.HoldsToken && FodderBehaviour.IsTravelling(robot.CurrentMoveId))
                            return true;
                    }
                }
                return false;
            }
        }

        bool OwnsRedToken()
        {
            foreach (var robot in _robots)
            {
                if (robot != null && robot.HoldsToken && robot.CurrentMoveIsRed)
                    return true;
            }
            return false;
        }

        bool OwnsRangedToken()
        {
            foreach (var robot in _robots)
            {
                if (robot != null && robot.HoldsRangedToken)
                    return true;
            }
            return false;
        }

        readonly List<SquadRobot> _robots = new List<SquadRobot>();
        readonly List<GunnerProjectile> _shots = new List<GunnerProjectile>();
        readonly HashSet<string> _killedSlots = new HashSet<string>();
        Transform _player;
        int _fightIndex;
        int _wave;
        int _maxAttackers = 1;
        int _minGapFrames;
        int _gapTimer;
        bool _wave2Started;
        SquadWave[] _waves;

        public static bool IsNoRewardSquad(string squadId)
        {
            return squadId == "FINAL_P1" || squadId == "FINAL_P2";
        }

        public void Begin(string squadId, int fightIndex, Transform player, SquadWave[] waves)
        {
            SquadId = squadId;
            _fightIndex = fightIndex;
            _player = player;
            _waves = waves;
            Active = true;
            Cleared = false;
            Hint = fightIndex == 1
                ? "White attack: parry. Face the attacker."
                : fightIndex == 2
                    ? "Red attack: dash sideways or jump. Cannot parry."
                    : "Mixed squad: parry white, dodge red.";
            if (IsNoRewardSquad(squadId))
            {
                SuppressScrap = true;
                ClearBonusXp = 0;
            }
            StartWave(0);
        }

        public void TickCombat()
        {
            if (!Active || Cleared)
                return;

            if (_gapTimer > 0)
                _gapTimer--;

            for (int i = _robots.Count - 1; i >= 0; i--)
            {
                if (_robots[i] == null)
                {
                    _robots.RemoveAt(i);
                    continue;
                }
                _robots[i].TickCombat();
                _robots[i].TickProjectile(CombatClock.StepSeconds);
            }

            MaybeAdvanceWaves();
        }

        public bool TryAcquireToken(SquadRobot robot, bool ranged, bool red)
        {
            if (robot == null || robot.HoldsToken || Cleared)
                return false;
            if (IntroductionHolding(robot))
                return false;
            if (_gapTimer > 0)
                return false;
            if (ranged && RangedAttackActive)
                return false;
            if (red && RedAttackActive)
                return false;

            int held = 0;
            foreach (var other in _robots)
            {
                if (other != null && other.HoldsToken)
                    held++;
            }

            int cap = Mathf.Min(2, _maxAttackers);
            if (held >= cap)
                return false;

            robot.MarkTokenHeld();
            _gapTimer = _minGapFrames;
            return true;
        }

        public void ReleaseToken(SquadRobot robot)
        {
        }

        public void RegisterProjectile(GunnerProjectile projectile)
        {
            if (projectile != null)
                _shots.Add(projectile);
        }

        public void NotifyShutdown(SquadRobot robot)
        {
            if (robot == null || _killedSlots.Contains(robot.SlotId))
                return;
            _killedSlots.Add(robot.SlotId);
            int scrap = SuppressScrap ? 0 : (robot.Data != null ? robot.Data.scrap : 0);
            ScrapAwarded += scrap;
            if (scrap > 0 && Game.Flow.RunState.Ensure().CreditScrap(robot.SlotId, scrap))
                Game.Greybox.ScrapIntake.Play(robot.SlotId, scrap, Game.Greybox.ScrapIntakeKind.Enemy, robot.transform.position);
            Hint = "Optional: E / RB for a deathblow on a broken robot.";
        }

        public void NoteBreak()
        {
            Hint = "Optional: E / RB for a deathblow on a broken robot.";
        }

        void MaybeAdvanceWaves()
        {
            if (_waves == null)
                return;

            if (_wave == 0 && _waves.Length > 1 && !_wave2Started)
            {
                var trigger = _waves[1].trigger;
                bool ready = trigger == WaveTrigger.OnWaveCleared ? WaveDown(0) : FirstDeathInWave(0);
                if (ready)
                {
                    _wave2Started = true;
                    StartWave(1);
                }
            }

            if (AllDead())
            {
                Cleared = true;
                Active = false;
                var run = Game.Flow.RunState.Ensure();
                if (!SuppressScrap)
                    run.TryCreditSquadClear(SquadId, ClearBonusXp);
                else
                    run.MarkSquadCleared(SquadId);
                if (SquadId == "FINAL_P2" && !run.FinalPatrolHealed)
                {
                    var vitals = _player != null ? _player.GetComponent<Game.Player.PlayerVitals>() : null;
                    vitals?.Heal(30f);
                    run.MarkFinalPatrolHealed();
                }
                Hint = $"{SquadId} cleared. Scrap {Game.Flow.RunState.Ensure().Scrap}.";
            }
        }

        void StartWave(int index)
        {
            _wave = index;
            var wave = _waves[index];
            _maxAttackers = wave.maxAttackers;
            _minGapFrames = wave.minGapFrames;
            foreach (var slot in wave.slots)
            {
                if (_killedSlots.Contains(slot.slotId))
                    continue;
                Spawn(slot);
            }
        }

        public int LivingCount()
        {
            int count = 0;
            foreach (var robot in _robots)
            {
                if (robot != null && robot.IsAlive)
                    count++;
            }
            return count;
        }

        public bool IntroductionHolding(SquadRobot robot)
        {
            // The earliest unseen robot goes first, so two of them never wait on each other.
            foreach (var other in _robots)
            {
                if (other != null && other.IsAlive && other.IntroPending)
                    return other != robot;
            }
            return false;
        }

        void Spawn(SquadSlot slot)
        {
            var kind = slot.kind;
            var data = EnemyContentFactory.LoadOrCreate(kind);
            if (data == null || (FodderContent.IsFodder(kind) && data.kind != kind))
            {
                Debug.LogError("Unknown enemy kind " + kind + " for slot " + slot.slotId + ". Restoring the original robot.");
                kind = slot.originalRecorded ? slot.originalKind : RobotKind.Striker;
                data = EnemyContentFactory.LoadOrCreate(kind);
            }
            if (kind == RobotKind.Gunner && EnemyContentFactory.RifleEnabled())
                data = EnemyContentFactory.WithRifleBeam(data);

            if (FodderContent.IsFodder(kind))
            {
                SpawnFodder(slot, kind, data);
                return;
            }

            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = slot.slotId;
            capsule.transform.position = slot.worldPosition;
            capsule.layer = 7;
            var robot = capsule.AddComponent<SquadRobot>();
            robot.ForceRedOpener = slot.forceRedOpener;
            robot.CanCloakThisInstance = slot.canCloak;
            robot.Configure(this, data, slot.slotId, _player, _fightIndex, capsule.GetComponent<Renderer>());
            RobotSquadVisual.Attach(capsule, kind);
            _robots.Add(robot);
        }

        void SpawnFodder(SquadSlot slot, RobotKind kind, EnemyData data)
        {
            var root = new GameObject(slot.slotId);
            float floorY = slot.worldPosition.y - 0.9f;
            root.transform.position = new Vector3(slot.worldPosition.x, floorY, slot.worldPosition.z);
            root.layer = 7;
            var robot = root.AddComponent<SquadRobot>();
            var fodder = root.AddComponent<FodderBehaviour>();
            robot.ForceRedOpener = slot.forceRedOpener;
            robot.Configure(this, data, slot.slotId, _player, _fightIndex, null);
            fodder.Bind(robot, floorY);
            robot.BindFodder(fodder);
            _robots.Add(robot);
            if (fodder.IntroPending)
            {
                string hint = FodderRoster.Hint(kind);
                if (!string.IsNullOrEmpty(hint))
                    Hint = hint;
            }
        }

        bool WaveDown(int waveIndex)
        {
            foreach (var slot in _waves[waveIndex].slots)
            {
                if (!_killedSlots.Contains(slot.slotId))
                    return false;
            }
            return true;
        }

        bool FirstDeathInWave(int waveIndex)
        {
            foreach (var slot in _waves[waveIndex].slots)
            {
                if (_killedSlots.Contains(slot.slotId))
                    return true;
            }
            return false;
        }

        bool AllDead()
        {
            if (_waves == null)
                return false;
            if (_waves.Length > 1 && !_wave2Started)
                return false;
            foreach (var wave in _waves)
            {
                foreach (var slot in wave.slots)
                {
                    if (!_killedSlots.Contains(slot.slotId))
                        return false;
                }
            }
            return true;
        }
    }

    public enum WaveTrigger
    {
        OnArenaTrigger,
        OnWaveCleared,
        OnFirstDeathInWave
    }

    [System.Serializable]
    public class SquadSlot
    {
        public string slotId;
        public RobotKind kind;
        public RobotKind originalKind;
        public bool originalRecorded;
        public Vector3 worldPosition;
        public bool forceRedOpener;
        public bool canCloak;
    }

    [System.Serializable]
    public class SquadWave
    {
        public WaveTrigger trigger;
        public int maxAttackers = 1;
        public int minGapFrames;
        public SquadSlot[] slots;
    }
}
