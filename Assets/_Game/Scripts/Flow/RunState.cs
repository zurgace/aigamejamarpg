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
        public string CheckpointId { get; private set; } = "CP0";
        public Vector3 CheckpointPosition { get; private set; } = new Vector3(0f, 0.9f, 2f);
        public int Scrap { get; private set; }
        public int TemperedEdge { get; private set; }
        public int PostureBreaker { get; private set; }
        public int ReinforcedPlating { get; private set; }
        public int TwinThrusters { get; private set; }
        public int HairIndex { get; private set; }
        public int Level { get; private set; } = 1;
        public int Xp { get; private set; }
        public bool DoubleJumpUnlocked { get; private set; }
        public bool AcrobaticsUnlocked { get; private set; }
        public bool Light4Unlocked => InRun && Level >= 3;
        public bool ChargedHeavyUnlocked => InRun && Level >= 4;
        public bool AirAttacksUnlocked => InRun && Level >= 5 && DoubleJumpUnlocked;
        public bool RiposteUnlocked => InRun && Level >= 6;
        public static event System.Action<int> OnLevelUp;
        public bool Sector1Blueprint { get; private set; }
        public bool Sector4Enabled { get; private set; }
        public bool MiyakoDefeated { get; private set; }
        public int RefinementCharges { get; private set; }
        public string PendingUpgradeId { get; private set; }
        readonly System.Collections.Generic.HashSet<string> _creditedSlots = new System.Collections.Generic.HashSet<string>();
        readonly System.Collections.Generic.HashSet<string> _clearedSquads = new System.Collections.Generic.HashSet<string>();
        readonly System.Collections.Generic.HashSet<string> _collectedCaches = new System.Collections.Generic.HashSet<string>();
        readonly System.Collections.Generic.HashSet<string> _gearStripped = new System.Collections.Generic.HashSet<string>();
        readonly System.Collections.Generic.HashSet<string> _seenGearTear = new System.Collections.Generic.HashSet<string>();
        readonly System.Collections.Generic.HashSet<string> _claimedGear = new System.Collections.Generic.HashSet<string>();
        readonly System.Collections.Generic.HashSet<string> _refinementBosses = new System.Collections.Generic.HashSet<string>();
        public string PendingGearTearSector { get; private set; }
        public string PendingGearTearBossId { get; private set; }
        public string PendingGearTearId { get; private set; }
        public string PendingGearTearScene { get; private set; }
        public string PendingGearTearScrapSlot { get; private set; }
        public int PendingGearTearScrap { get; private set; }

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
            HairIndex = HairPalette.Load();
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

        public bool OverrideSector2Boss(string bossId)
        {
            if (Lineup == null || string.IsNullOrEmpty(bossId) || bossId == ChosenId)
                return false;
            for (int i = 0; i < Lineup.sectorIds.Count; i++)
            {
                if (Lineup.sectorIds[i] != "sector2")
                    continue;
                Lineup.bossIds[i] = bossId;
                Lineup.operatorIds.Clear();
                if (_roster != null && _roster.girls != null)
                {
                    foreach (var girl in _roster.girls)
                    {
                        if (girl == null || girl.id == ChosenId || girl.id == "G9" || Lineup.bossIds.Contains(girl.id))
                            continue;
                        Lineup.operatorIds.Add(girl.id);
                    }
                }
                LineupRoller.OrderOperators(Lineup);
                return true;
            }
            return false;
        }

        public void BeginRun(GirlData chosen)
        {
            if (chosen == null)
                return;
            if (_roster == null)
                _roster = Resources.Load<BossRoster>("Boss/BossRoster");

            uint seed = LineupRoller.NewSeed();
            Lineup = LineupRoller.Roll(_roster, chosen.id, seed);
            Sector4Enabled = Sector4Route.Ready && chosen.id != "G9";
            ChosenId = chosen.id;
            ChosenName = chosen.displayName;
            InRun = true;
            Scrap = 0;
            Level = 1;
            Xp = 0;
            DoubleJumpUnlocked = false;
            AcrobaticsUnlocked = false;
            SignatureAbility = null;
            TemperedEdge = 0;
            PostureBreaker = 0;
            ReinforcedPlating = 0;
            TwinThrusters = 0;
            Sector1Blueprint = true;
            MiyakoDefeated = false;
            RefinementCharges = 0;
            _refinementBosses.Clear();
            HairIndex = HairPalette.Load();
            PendingUpgradeId = null;
            _creditedSlots.Clear();
            _clearedSquads.Clear();
            _collectedCaches.Clear();
            _gearStripped.Clear();
            _seenGearTear.Clear();
            _claimedGear.Clear();
            ClearPendingGearTear();
            _sceneCheckpoints.Clear();
            _sceneCheckpointIds.Clear();
            SetCheckpoint("CP0", GameFlow.Sector1Scene, new Vector3(0f, 0.9f, 2f));
            Game.Greybox.Sector2FoundryBootstrap.DebugForceNoa = false;
            FlowEvents.RaiseGirlSelected(chosen.id);
        }

        public void ClearRun()
        {
            InRun = false;
            ChosenId = null;
            ChosenName = null;
            Lineup = null;
            Scrap = 0;
            Level = 1;
            Xp = 0;
            DoubleJumpUnlocked = false;
            AcrobaticsUnlocked = false;
            SignatureAbility = null;
            TemperedEdge = 0;
            PostureBreaker = 0;
            ReinforcedPlating = 0;
            TwinThrusters = 0;
            Sector1Blueprint = false;
            Sector4Enabled = false;
            MiyakoDefeated = false;
            RefinementCharges = 0;
            _refinementBosses.Clear();
            PendingUpgradeId = null;
            _creditedSlots.Clear();
            _clearedSquads.Clear();
            _collectedCaches.Clear();
            _gearStripped.Clear();
            _seenGearTear.Clear();
            _claimedGear.Clear();
            ClearPendingGearTear();
            _sceneCheckpoints.Clear();
            _sceneCheckpointIds.Clear();
            SetCheckpoint("CP0", GameFlow.Sector1Scene, new Vector3(0f, 0.9f, 2f));
            Game.Greybox.Sector2FoundryBootstrap.DebugForceNoa = false;
        }

        public bool TrySpend(int cost)
        {
            if (cost < 0 || Scrap < cost)
                return false;
            Scrap -= cost;
            return true;
        }

        public int UpgradeLevel(string id)
        {
            switch (id)
            {
                case "tempered_edge": return TemperedEdge;
                case "posture_breaker": return PostureBreaker;
                case "reinforced_plating": return ReinforcedPlating;
                case "twin_thrusters": return TwinThrusters;
                default: return 0;
            }
        }

        public void SetUpgradeLevel(string id, int level)
        {
            switch (id)
            {
                case "tempered_edge": TemperedEdge = level; break;
                case "posture_breaker": PostureBreaker = level; break;
                case "reinforced_plating": ReinforcedPlating = level; break;
                case "twin_thrusters": TwinThrusters = level; break;
            }
        }

        public void UnlockSector1Blueprint()
        {
            Sector1Blueprint = true;
        }

        public void SetHairIndex(int index)
        {
            HairIndex = Mathf.Clamp(index, 0, HairPalette.Colors.Length - 1);
        }

        readonly System.Collections.Generic.Dictionary<string, Vector3> _sceneCheckpoints = new System.Collections.Generic.Dictionary<string, Vector3>();
        readonly System.Collections.Generic.Dictionary<string, string> _sceneCheckpointIds = new System.Collections.Generic.Dictionary<string, string>();

        public void SetCheckpoint(string id, string scene, Vector3 position)
        {
            if (_sceneCheckpointIds.TryGetValue(scene, out var existing) && Rank(id) < Rank(existing))
                return;
            CheckpointId = id;
            CheckpointScene = scene;
            CheckpointPosition = position;
            _sceneCheckpoints[scene] = position;
            _sceneCheckpointIds[scene] = id;
        }

        static int Rank(string id)
        {
            switch (id)
            {
                case "CP0": return 0;
                case "CP1": return 1;
                case "CP2": return 2;
                case "S2_CP0": return 0;
                case "S2_G1": return 1;
                case "S2_CP1": return 2;
                case "S2_CP2": return 3;
                case "S2_CP3": return 4;
                case "S2_A1": return 5;
                case "S2_A2": return 6;
                case "S2_CP4": return 7;
                case "S3_Start": return 0;
                case "C1": return 1;
                case "C2": return 2;
                case "C3": return 3;
                case "S3_CP1": return 4;
                case "S3_GATE": return 5;
                case "S3_ARENA": return 6;
                case "S4_CP0": return 0;
                case "S4_C1": return 1;
                case "S4_C2": return 2;
                case "S4_CP1": return 3;
                case "S4_CP2": return 4;
                case "S4_CP3": return 5;
                case "FINAL_APPROACH": return 0;
                case "FINAL_FA1": return 1;
                case "FINAL_FA2": return 2;
                case "FINAL_GATE": return 3;
                case "T0": return 0;
                case "T0_Combat": return 1;
                case "K1": return 0;
                default: return 0;
            }
        }

        public void BeginPendingUpgrade(string id)
        {
            PendingUpgradeId = id;
        }

        public void CompletePendingUpgrade()
        {
            if (string.IsNullOrEmpty(PendingUpgradeId))
                return;
            SetUpgradeLevel(PendingUpgradeId, UpgradeLevel(PendingUpgradeId) + 1);
            PendingUpgradeId = null;
        }

        public bool HasCheckpoint(string scene) => _sceneCheckpoints.ContainsKey(scene);

        public void UseCheckpointForScene(string scene)
        {
            CheckpointScene = scene;
            if (_sceneCheckpoints.TryGetValue(scene, out var position))
                CheckpointPosition = position;
            else if (scene == GameFlow.BossScene)
                CheckpointPosition = new Vector3(0f, 0.9f, -6f);
            else if (scene == GameFlow.Sector1Scene)
                CheckpointPosition = new Vector3(0f, 0.9f, 2f);
            else if (scene == GameFlow.Sector2Scene)
                CheckpointPosition = new Vector3(0f, 0.9f, 4f);
            else if (scene == GameFlow.Sector3Scene)
                CheckpointPosition = new Vector3(0f, 12.9f, 0f);
            else if (scene == GameFlow.Sector3ArenaScene)
                CheckpointPosition = new Vector3(0f, 0.9f, -18f);
            else if (scene == GameFlow.Sector4Scene)
                CheckpointPosition = new Vector3(0f, -47.1f, 4f);
            else if (scene == GameFlow.FinalScene)
                CheckpointPosition = new Vector3(0f, 0.9f, -76f);
            else if (scene == GameFlow.TutorialScene)
                CheckpointPosition = new Vector3(0f, 0.9f, 2f);
            else if (scene == GameFlow.HomeBaseScene)
                CheckpointPosition = new Vector3(0f, 0.9f, 4f);
            if (_sceneCheckpointIds.TryGetValue(scene, out var id))
                CheckpointId = id;
            else if (scene == GameFlow.Sector3Scene)
                CheckpointId = "S3_Start";
        }

        public bool CreditScrap(string slotId, int amount)
        {
            if (string.IsNullOrEmpty(slotId) || amount <= 0 || !_creditedSlots.Add(slotId))
                return false;
            Scrap += amount;
            AddXp(amount);
            return true;
        }

        public bool CollectCache(string cacheId, int amount)
        {
            if (!_collectedCaches.Add(cacheId))
                return false;
            Scrap += amount;
            AddXp(amount);
            return true;
        }

        static readonly int[] LevelXp = { 0, 0, 60, 135, 210, 290, 440, 550, 720, 780, 840 };

        public void AddXp(int amount)
        {
            if (amount <= 0)
                return;
            Xp += amount;
            if (Level >= 10)
                return;
            int before = Level;
            while (Level < 10 && Xp >= LevelXp[Level + 1])
                Level++;
            if (Level > before)
            {
                var vitals = Object.FindAnyObjectByType<Game.Player.PlayerVitals>();
                vitals?.RestoreLevelGain((Level - before) * 10f);
                for (int level = before + 1; level <= Level; level++)
                    OnLevelUp?.Invoke(level);
            }
        }

        public void UnlockDoubleJump()
        {
            DoubleJumpUnlocked = true;
        }

        public void UnlockAcrobatics()
        {
            AcrobaticsUnlocked = true;
        }

        public string SignatureAbility { get; private set; }

        public void GrantSignature(string abilityId)
        {
            SignatureAbility = abilityId;
        }

        public bool CacheCollected(string cacheId) => _collectedCaches.Contains(cacheId);

        public void MarkSquadCleared(string squadId)
        {
            if (!string.IsNullOrEmpty(squadId))
                _clearedSquads.Add(squadId);
        }

        public bool SquadCleared(string squadId) => _clearedSquads.Contains(squadId);

        public void BeginGearTear(string sectorId, string bossId, string gearId, int scrap, string scrapSlot, string nextScene)
        {
            PendingGearTearSector = sectorId;
            PendingGearTearBossId = bossId;
            PendingGearTearId = gearId;
            PendingGearTearScrap = scrap;
            PendingGearTearScrapSlot = scrapSlot;
            PendingGearTearScene = nextScene;
        }

        public void MarkGearStripped(string bossId)
        {
            if (!string.IsNullOrEmpty(bossId))
                _gearStripped.Add(bossId);
        }

        public bool GearStripped(string bossId) => !string.IsNullOrEmpty(bossId) && _gearStripped.Contains(bossId);

        public void MarkMiyakoDefeated()
        {
            MiyakoDefeated = true;
        }

        public void MarkGearTearSeen(string bossId)
        {
            if (string.IsNullOrEmpty(bossId))
                return;
            _seenGearTear.Add(bossId);
            PlayerPrefs.SetInt("gearTear.seen." + bossId, 1);
            PlayerPrefs.Save();
        }

        public bool SeenGearTear(string bossId)
        {
            if (string.IsNullOrEmpty(bossId))
                return false;
            return _seenGearTear.Contains(bossId) || PlayerPrefs.GetInt("gearTear.seen." + bossId, 0) == 1;
        }

        public void GrantRefinementCharge(string bossId)
        {
            if (string.IsNullOrEmpty(bossId) || !_refinementBosses.Add(bossId))
                return;
            RefinementCharges++;
        }

        public bool TrySpendRefinementCharge()
        {
            if (RefinementCharges <= 0)
                return false;
            RefinementCharges--;
            return true;
        }

        public void ClaimGear(string gearId)
        {
            if (!string.IsNullOrEmpty(gearId))
                _claimedGear.Add(gearId);
        }

        public bool GearClaimed(string gearId) => !string.IsNullOrEmpty(gearId) && _claimedGear.Contains(gearId);

        public void ClearPendingGearTear()
        {
            PendingGearTearSector = null;
            PendingGearTearBossId = null;
            PendingGearTearId = null;
            PendingGearTearScene = null;
            PendingGearTearScrapSlot = null;
            PendingGearTearScrap = 0;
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
