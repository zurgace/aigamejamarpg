using Game.Data;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// Persistent run data for the greybox flow. Survives scene loads.
    /// </summary>
    public class RunState : MonoBehaviour
    {
        public static RunState Instance { get; private set; }

        public bool InRun { get; private set; }
        public string ChosenId { get; private set; }
        public string ChosenName { get; private set; }
        public RunLineup Lineup { get; private set; }
        public string CheckpointScene { get; private set; } = GameFlow.Sector1Scene;

        BossRoster _roster;

        public static RunState Ensure()
        {
            if (Instance != null)
                return Instance;
            var existing = FindAnyObjectByType<RunState>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }

            var go = new GameObject("RunState");
            DontDestroyOnLoad(go);
            return go.AddComponent<RunState>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            _roster = Resources.Load<BossRoster>("Boss/BossRoster");
        }

        public GirlData[] Girls()
        {
            if (_roster != null && _roster.girls != null && _roster.girls.Length > 0)
                return _roster.girls;
            return Resources.LoadAll<GirlData>("Girls");
        }

        public GirlData FindGirl(string id)
        {
            foreach (var girl in Girls())
            {
                if (girl != null && girl.id == id)
                    return girl;
            }
            return null;
        }

        public void BeginRun(GirlData chosen)
        {
            if (chosen == null)
                return;
            if (_roster == null)
                _roster = Resources.Load<BossRoster>("Boss/BossRoster");

            uint seed = LineupRoller.NewSeed();
            Lineup = LineupRoller.Roll(_roster, chosen.id, seed);
            ChosenId = chosen.id;
            ChosenName = chosen.displayName;
            InRun = true;
            CheckpointScene = GameFlow.Sector1Scene;
            FlowEvents.RaiseGirlSelected(chosen.id);
        }

        public void ClearRun()
        {
            InRun = false;
            ChosenId = null;
            ChosenName = null;
            Lineup = null;
            CheckpointScene = GameFlow.Sector1Scene;
        }

        public string BossNameForSector(string sectorId)
        {
            if (Lineup == null)
                return "";
            for (int i = 0; i < Lineup.sectorIds.Count; i++)
            {
                if (Lineup.sectorIds[i] == sectorId)
                {
                    var girl = FindGirl(Lineup.bossIds[i]);
                    return girl != null ? girl.displayName : Lineup.bossIds[i];
                }
            }
            return "";
        }
    }
}
