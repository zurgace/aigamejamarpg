using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Full-width arena trigger. Latches on the player, then starts the squad director.
    /// Greybox prototype places S1, S2 and S3 on the existing arena floor.
    /// </summary>
    public class SquadTrigger : MonoBehaviour
    {
        [SerializeField] string squadId = "S1";
        [SerializeField] int fightIndex = 1;
        [SerializeField] float spawnDelay = 0.8f;

        SquadDirector _director;
        Transform _player;
        bool _latched;
        float _delay;
        SquadWave[] _waves;
        GameObject _entryBarrier;
        GameObject _exitBarrier;
        string _requiresSquad;

        public SquadDirector Director => _director;
        public bool Latched => _latched;
        public int ClearBonusXp = 10;

        public static bool AnyEncounterActive()
        {
            foreach (var trigger in FindObjectsByType<SquadTrigger>())
            {
                if (trigger == null || !trigger._latched)
                    continue;
                if (Game.Flow.RunState.Ensure().SquadCleared(trigger.squadId))
                    continue;
                if (trigger._director != null && trigger._director.Cleared)
                    continue;
                return true;
            }
            return false;
        }

        public static void ResetActiveSquads()
        {
            foreach (var trigger in FindObjectsByType<SquadTrigger>())
                trigger.ResetIfUncleared();
        }

        public void ResetIfUncleared()
        {
            if (Game.Flow.RunState.Ensure().SquadCleared(squadId))
                return;
            if (_director != null)
            {
                foreach (var robot in FindObjectsByType<SquadRobot>())
                {
                    if (robot != null && robot.SlotId != null && robot.SlotId.StartsWith(squadId))
                        Destroy(robot.gameObject);
                }
                Destroy(_director.gameObject);
                _director = null;
            }
            _latched = false;
            _delay = spawnDelay;
            SetBarrier(_entryBarrier, false);
            SetBarrier(_exitBarrier, true);
            if (_player != null && PrerequisiteMet())
            {
                var box = GetComponent<BoxCollider>();
                if (box != null && box.bounds.Contains(_player.position))
                {
                    _latched = true;
                    _delay = spawnDelay;
                    SetBarrier(_entryBarrier, true);
                }
            }
        }

        public void RequireSquad(string squadId)
        {
            _requiresSquad = squadId;
        }

        bool PrerequisiteMet()
        {
            return string.IsNullOrEmpty(_requiresSquad) || Game.Flow.RunState.Ensure().SquadCleared(_requiresSquad);
        }

        public void Configure(string id, int fight, Transform player, Vector3 center, Vector3 size, SquadWave[] waves)
        {
            squadId = id;
            fightIndex = fight;
            _player = player;
            FodderRoster.Apply(id, waves);
            _waves = waves;
            transform.position = center;
            var box = gameObject.GetComponent<BoxCollider>();
            if (box == null)
                box = gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
        }

        public void SetBarriers(GameObject entry, GameObject exit)
        {
            _entryBarrier = entry;
            _exitBarrier = exit;
            bool open = Game.Flow.RunState.Ensure().SquadCleared(squadId);
            SetBarrier(_entryBarrier, !open && _latched);
            SetBarrier(_exitBarrier, !open);
        }

        static void SetBarrier(GameObject barrier, bool closed)
        {
            if (barrier != null)
                barrier.SetActive(closed);
        }

        void Update()
        {
            if (_director != null)
            {
                for (int i = 0; i < CombatClock.StepsThisFrame; i++)
                    _director.TickCombat();
                if (_director.Cleared)
                {
                    SetBarrier(_entryBarrier, false);
                    SetBarrier(_exitBarrier, false);
                }
            }

            if (!_latched && PrerequisiteMet() && _player != null)
            {
                var box = GetComponent<BoxCollider>();
                if (box != null && box.bounds.Contains(_player.position))
                {
                    _latched = true;
                    _delay = spawnDelay;
                    SetBarrier(_entryBarrier, true);
                    SetBarrier(_exitBarrier, true);
                }
            }

            if (!_latched || _director != null)
                return;

            _delay -= Time.deltaTime;
            if (_delay <= 0f)
                StartSquad();
        }

        void OnTriggerEnter(Collider other)
        {
            if (_latched || !PrerequisiteMet())
                return;
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            _latched = true;
            _delay = spawnDelay;
            SetBarrier(_entryBarrier, true);
            SetBarrier(_exitBarrier, true);
        }

        void StartSquad()
        {
            var go = new GameObject(squadId + "_Director");
            go.transform.SetParent(transform, false);
            _director = go.AddComponent<SquadDirector>();
            _director.Begin(squadId, fightIndex, _player, _waves);
            _director.ClearBonusXp = FodderRoster.ClearBonus(squadId, ClearBonusXp);
        }

        public static SquadWave[] BuildS1(Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 1, 0, Slot("S1_Striker_A", RobotKind.Striker, origin, 0f, 12f)),
                Wave(WaveTrigger.OnWaveCleared, 1, 0,
                    Slot("S1_Striker_B", RobotKind.Striker, origin, -4f, 10f),
                    Slot("S1_Striker_C", RobotKind.Striker, origin, 4f, 10f))
            };
        }

        public static SquadWave[] BuildS2(Vector3 origin)
        {
            var striker = Slot("S2_Striker_A", RobotKind.Striker, origin, -4f, 8f);
            striker.forceRedOpener = true;
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 1, 0, striker),
                Wave(WaveTrigger.OnWaveCleared, 2, 45,
                    Slot("S2_Striker_B", RobotKind.Striker, origin, 4f, 8f),
                    Slot("S2_Gunner_A", RobotKind.Gunner, origin, 0f, 16f, 1f))
            };
        }

        public static SquadWave[] BuildS3MvpS3(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -2f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 2f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, -6f, 8f)),
                Wave(WaveTrigger.OnFirstDeathInWave, 2, 30,
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 6f, 2f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, -6f, 2f),
                    Slot(squadId + "_Striker_E", RobotKind.Striker, origin, 0f, 4f))
            };
        }

        public static SquadWave[] BuildS3MvpS4(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -4f, 6f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, 0f, 12f, 1.9f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 30,
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 4f, 6f),
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, 4f, 12f, 1.9f))
            };
        }

        public static SquadWave[] BuildS2MvpS1(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 45,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 0f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, -6f, 6f)),
                Wave(WaveTrigger.OnFirstDeathInWave, 2, 45,
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 4f, 2f),
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, 6f, 6f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, 0f, 4f))
            };
        }

        public static SquadWave[] BuildS2MvpS2(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 36,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -6f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, -2f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, -4f, 8f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 36,
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 2f, 2f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, 6f, 2f),
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, 4f, 8f),
                    Slot(squadId + "_Striker_E", RobotKind.Striker, origin, 0f, 4f))
            };
        }

        public static SquadWave[] BuildS3MvpS1(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 36,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, 0f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 4f, 2f)),
                Wave(WaveTrigger.OnFirstDeathInWave, 2, 36,
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, 0f, 6f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, 2f, 4f))
            };
        }

        public static SquadWave[] BuildS3MvpS2(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, 6f, 8f),
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, 0f, 8f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 30,
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 4f, 2f),
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Gunner_C", RobotKind.Gunner, origin, -6f, 8f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, 0f, 4f))
            };
        }

        public static SquadWave[] BuildFinalPatrol1(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 0f, 2f),
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 4f, 2f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, -2f, 5f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, 6f, 8f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 30,
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, -6f, 6f),
                    Slot(squadId + "_Striker_E", RobotKind.Striker, origin, 0f, 4f),
                    Slot(squadId + "_Striker_F", RobotKind.Striker, origin, 4f, 5f),
                    Slot(squadId + "_Gunner_C", RobotKind.Gunner, origin, 6f, 8f))
            };
        }

        public static SquadWave[] BuildFinalPatrol2(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, 0f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 4f, 2f),
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, -2f, 5f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, 6f, 8f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 30,
                    Slot(squadId + "_Striker_E", RobotKind.Striker, origin, 0f, 6f),
                    Slot(squadId + "_Striker_F", RobotKind.Striker, origin, -4f, 4f),
                    Slot(squadId + "_Striker_G", RobotKind.Striker, origin, 4f, 3f),
                    Slot(squadId + "_Striker_H", RobotKind.Striker, origin, 2f, 8f))
            };
        }

        public static SquadWave[] BuildFinalMvpS1(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -4f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 0f, 2f),
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 4f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, -6f, 8f),
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, 6f, 8f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 30,
                    Slot(squadId + "_Striker_D", RobotKind.Striker, origin, 0f, 4f))
            };
        }

        public static SquadWave[] BuildFinalMvpS2(string squadId, Vector3 origin)
        {
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot(squadId + "_Striker_A", RobotKind.Striker, origin, -3f, 2f),
                    Slot(squadId + "_Striker_B", RobotKind.Striker, origin, 3f, 2f),
                    Slot(squadId + "_Gunner_A", RobotKind.Gunner, origin, -6f, 8f),
                    Slot(squadId + "_Gunner_B", RobotKind.Gunner, origin, 0f, 8f),
                    Slot(squadId + "_Gunner_C", RobotKind.Gunner, origin, 6f, 8f)),
                Wave(WaveTrigger.OnWaveCleared, 2, 30,
                    Slot(squadId + "_Striker_C", RobotKind.Striker, origin, 0f, 4f))
            };
        }

        public static SquadWave[] BuildS3(Vector3 origin)
        {
            var lancerB = Slot("S3_Lancer_B", RobotKind.Lancer, origin, 4f, 12f);
            lancerB.canCloak = true;
            return new[]
            {
                Wave(WaveTrigger.OnArenaTrigger, 2, 30,
                    Slot("S3_Lancer_A", RobotKind.Lancer, origin, -4f, 12f),
                    Slot("S3_Striker_A", RobotKind.Striker, origin, 0f, 16f)),
                Wave(WaveTrigger.OnFirstDeathInWave, 2, 30,
                    lancerB,
                    Slot("S3_Striker_B", RobotKind.Striker, origin, 4f, 10f))
            };
        }

        static SquadWave Wave(WaveTrigger trigger, int maxAttackers, int gap, params SquadSlot[] slots)
        {
            return new SquadWave
            {
                trigger = trigger,
                maxAttackers = maxAttackers,
                minGapFrames = gap,
                slots = slots
            };
        }

        static SquadSlot Slot(string id, RobotKind kind, Vector3 origin, float x, float z, float y = 0.9f)
        {
            return new SquadSlot
            {
                slotId = id,
                kind = kind,
                worldPosition = origin + new Vector3(x, y, z)
            };
        }
    }
}
