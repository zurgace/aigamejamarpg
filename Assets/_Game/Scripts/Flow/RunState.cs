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

        public void ClaimInstance()
        {
            Instance = this;
        }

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
        public int ScrapWallet { get; private set; }
        public int ScrapEarned { get; private set; }
        public int PrinterTier { get; private set; }
        public int CasterTier { get; private set; }
        public static event System.Action WalletChanged;
        readonly System.Collections.Generic.List<string> _ownedAbilities = new System.Collections.Generic.List<string>();
        readonly string[] _equippedSlots = new string[3];
        readonly System.Collections.Generic.Dictionary<string, int> _abilityLevels = new System.Collections.Generic.Dictionary<string, int>();
        readonly System.Collections.Generic.HashSet<string> _defeatedSectors = new System.Collections.Generic.HashSet<string>();
        public bool HasReturnAnchor { get; private set; }
        public string ReturnScene { get; private set; }
        public string ReturnPrinterId { get; private set; }
        public Vector3 ReturnPosition { get; private set; }
        public Quaternion ReturnRotation { get; private set; }
        public float ReturnCameraYaw { get; private set; }
        public string ReturnCheckpointId { get; private set; }
        public string ReturnCheckpointScene { get; private set; }
        public Vector3 ReturnCheckpointPosition { get; private set; }
        public Vector3 ReturnSpawnPosition { get; private set; }
        public float ReturnHp { get; private set; }
        public float ReturnPosture { get; private set; }
        public float ReturnFocus { get; private set; }
        public float ReturnQuickDrawCooldown { get; private set; }
        public float ReturnPistonCooldown { get; private set; }
        public float ReturnLanternCooldown { get; private set; }
        public bool HasStoredResources { get; private set; }
        public float StoredMana { get; private set; }
        public float StoredStamina { get; private set; }

        public void StoreResources(float mana, float stamina)
        {
            HasStoredResources = true;
            StoredMana = mana;
            StoredStamina = stamina;
        }
        public bool DoubleJumpUnlocked { get; private set; }
        public bool AcrobaticsUnlocked { get; private set; }
        public bool Light4Unlocked => InRun && Level >= 3;
        public bool ChargedHeavyUnlocked => InRun && Level >= 4;
        public bool AirAttacksUnlocked => InRun && Level >= 5 && DoubleJumpUnlocked;
        public bool RiposteUnlocked => InRun && Level >= 6;
        public static event System.Action<int> OnLevelUp;
        public bool Sector1Blueprint { get; private set; }
        public bool ConductorDefeated { get; private set; }
        public bool FinalPatrolHealed { get; private set; }
        public bool Sector1BossDefeated { get; private set; }
        public bool Sector2BossDefeated { get; private set; }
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
            if (Application.isPlaying)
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
            if (Application.isPlaying)
                DontDestroyOnLoad(gameObject);
            _roster = Resources.Load<BossRoster>("Boss/BossRoster");
            HairIndex = HairPalette.Load();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public GirlData[] Girls()
        {
            if (_roster != null && _roster.girls != null && _roster.girls.Length > 0)
                return _roster.girls;
            return Resources.LoadAll<GirlData>("Girls");
        }

        public GirlData[] PickableGirls()
        {
            var girls = Girls();
            if (girls == null)
                return new GirlData[0];
            var pickable = new System.Collections.Generic.List<GirlData>();
            foreach (var girl in girls)
            {
                if (girl != null && girl.id != "G9")
                    pickable.Add(girl);
            }
            return pickable.ToArray();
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
            if (chosen == null || chosen.id == "G9")
                return;
            if (_roster == null)
                _roster = Resources.Load<BossRoster>("Boss/BossRoster");

            uint seed = LineupRoller.NewSeed();
            Lineup = LineupRoller.Roll(_roster, chosen.id, seed);
            ChosenId = chosen.id;
            ChosenName = chosen.displayName;
            InRun = true;
            Game.Player.PlayerResources.ClearTraversalFlags();
            Game.Enemies.FodderRoster.ResetRun();
            Game.Greybox.MiyakoHealer.ResetRun();
            Scrap = 0;
            Level = 1;
            Xp = 0;
            ResetHomeBaseState();
            DoubleJumpUnlocked = false;
            AcrobaticsUnlocked = false;
            SignatureAbility = null;
            TemperedEdge = 0;
            PostureBreaker = 0;
            ReinforcedPlating = 0;
            TwinThrusters = 0;
            Sector1Blueprint = true;
            FinalPatrolHealed = false;
            ConductorDefeated = false;
            Sector1BossDefeated = false;
            Sector2BossDefeated = false;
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
            Game.Player.PlayerResources.ClearTraversalFlags();
            ChosenId = null;
            ChosenName = null;
            Lineup = null;
            Scrap = 0;
            Level = 1;
            Xp = 0;
            ResetHomeBaseState();
            DoubleJumpUnlocked = false;
            AcrobaticsUnlocked = false;
            SignatureAbility = null;
            TemperedEdge = 0;
            PostureBreaker = 0;
            ReinforcedPlating = 0;
            TwinThrusters = 0;
            Sector1Blueprint = false;
            FinalPatrolHealed = false;
            ConductorDefeated = false;
            Sector1BossDefeated = false;
            Sector2BossDefeated = false;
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

        public static int CheckpointRank(string id) => Rank(id);

        static int Rank(string id)
        {
            switch (id)
            {
                case "CP0": return 0;
                case "CP_S1_PRE": return 1;
                case "S1-RC": return 2;
                case "S1-JQ": return 3;
                case "CP_S1_POST": return 4;
                case "CP1": return 5;
                case "CP2": return 6;
                case "S2_CP0": return 0;
                case "S2-RC": return 1;
                case "S2-JQ": return 2;
                case "S2_G1": return 3;
                case "S2_CP1": return 4;
                case "S2_CP2": return 5;
                case "S2_CP3": return 6;
                case "S2_A1": return 7;
                case "S2_A2": return 8;
                case "S2_CP4": return 9;
                case "S3_Start": return 0;
                case "S3-RC": return 1;
                case "S3-JQ": return 2;
                case "C1": return 3;
                case "C2": return 4;
                case "C3": return 5;
                case "S3_CP1": return 6;
                case "S3_GATE": return 7;
                case "S3_ARENA": return 8;
                case "FINAL_START": return 0;
                case "FINAL_P_MID": return 1;
                case "FINAL_APPROACH": return 2;
                case "FINAL_FA1": return 3;
                case "FINAL_FA2": return 4;
                case "FINAL_GATE": return 5;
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

        public static string RemapRetiredScene(string scene)
        {
            if (scene != "Sector4_LanternWard")
                return scene;
            var run = Instance;
            if (run != null && run.SectorDefeated("sector3"))
                return GameFlow.FinalScene;
            return GameFlow.HomeBaseScene;
        }

        void RemapRetiredCheckpoint(ref string id, ref string scene, ref Vector3 position)
        {
            bool retired = scene == "Sector4_LanternWard" || (!string.IsNullOrEmpty(id) && id.StartsWith("S4_"));
            if (!retired)
                return;
            if (SectorDefeated("sector3"))
            {
                id = "FINAL_START";
                scene = GameFlow.FinalScene;
                position = new Vector3(0f, 0.9f, -120.5f);
            }
            else
            {
                id = "K1";
                scene = GameFlow.HomeBaseScene;
                position = new Vector3(0f, 0.9f, 4f);
            }
        }

        public void UseCheckpointForScene(string scene)
        {
            scene = RemapRetiredScene(scene);
            CheckpointScene = scene;
            if (_sceneCheckpointIds.TryGetValue(scene, out var remappedId) && remappedId != null && remappedId.StartsWith("S4_"))
            {
                string retiredId = remappedId;
                string checkpointScene = scene;
                Vector3 retiredPosition = _sceneCheckpoints.TryGetValue(scene, out var stored) ? stored : CheckpointPosition;
                RemapRetiredCheckpoint(ref retiredId, ref checkpointScene, ref retiredPosition);
                RestoreCheckpoint(retiredId, checkpointScene, retiredPosition);
                return;
            }
            if (_sceneCheckpoints.TryGetValue(scene, out var checkpointPosition))
                CheckpointPosition = checkpointPosition;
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
            else if (scene == GameFlow.FinalScene)
                CheckpointPosition = new Vector3(0f, 0.9f, -120.5f);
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
            ScrapWallet += amount;
            ScrapEarned += amount;
            WalletChanged?.Invoke();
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
                var resources = Object.FindAnyObjectByType<Game.Player.PlayerResources>();
                for (int gained = 0; gained < Level - before; gained++)
                    resources?.AddLevelMana();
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

        public void StoreSignature(string abilityId)
        {
            if (string.IsNullOrEmpty(abilityId) || abilityId == "LanternExchange" || _ownedAbilities.Contains(abilityId))
                return;
            _ownedAbilities.Add(abilityId);
            _abilityLevels[abilityId] = 1;
        }

        public void GrantSignature(string abilityId)
        {
            if (abilityId == "LanternExchange")
                return;
            SignatureAbility = abilityId;
            if (string.IsNullOrEmpty(abilityId) || _ownedAbilities.Contains(abilityId))
                return;
            _ownedAbilities.Add(abilityId);
            _abilityLevels[abilityId] = 1;
        }

        public int OwnedAbilityCount => _ownedAbilities.Count;

        public string EquippedAbilityAt(int slot)
        {
            if (slot == 0)
                return SignatureAbility;
            if (slot > 0 && slot < _equippedSlots.Length)
                return _equippedSlots[slot];
            return null;
        }

        public string OwnedAbilityAt(int index)
        {
            if (index < 0 || index >= _ownedAbilities.Count)
                return null;
            return _ownedAbilities[index];
        }

        public int AbilityLevel(string abilityId)
        {
            if (string.IsNullOrEmpty(abilityId))
                return 0;
            return _abilityLevels.TryGetValue(abilityId, out int level) ? level : 0;
        }

        public float AbilityMultiplier(string abilityId)
        {
            int level = AbilityLevel(abilityId);
            if (level >= 3)
                return 1.4f;
            if (level == 2)
                return 1.2f;
            return 1f;
        }

        public bool TryEquipAbility(string abilityId)
        {
            if (string.IsNullOrEmpty(abilityId) || !_ownedAbilities.Contains(abilityId))
                return false;
            SignatureAbility = abilityId;
            return true;
        }

        public bool TryRefineAbility(string abilityId)
        {
            if (string.IsNullOrEmpty(abilityId) || !_ownedAbilities.Contains(abilityId))
                return false;
            int level = AbilityLevel(abilityId);
            if (level >= 3)
                return false;
            if (!TrySpendRefinementCharge())
                return false;
            _abilityLevels[abilityId] = level + 1;
            return true;
        }

        public bool TrySpendWallet(int cost)
        {
            if (cost < 0 || cost > ScrapWallet)
                return false;
            ScrapWallet -= cost;
            WalletChanged?.Invoke();
            return true;
        }

        public void MarkSectorDefeated(string sectorId)
        {
            if (!string.IsNullOrEmpty(sectorId))
                _defeatedSectors.Add(sectorId);
        }

        public bool SectorDefeated(string sectorId)
        {
            return !string.IsNullOrEmpty(sectorId) && _defeatedSectors.Contains(sectorId);
        }

        public void RestoreCheckpoint(string id, string scene, Vector3 position)
        {
            RemapRetiredCheckpoint(ref id, ref scene, ref position);
            CheckpointId = id;
            CheckpointScene = scene;
            CheckpointPosition = position;
            if (string.IsNullOrEmpty(scene))
                return;
            _sceneCheckpoints[scene] = position;
            _sceneCheckpointIds[scene] = id;
        }

        public void SaveReturnAnchor(string scene, string printerId, Vector3 position, Quaternion rotation, float cameraYaw, string checkpointId, string checkpointScene, Vector3 checkpointPosition, Vector3 spawnPosition, float hp, float posture, float focus, float quickDraw, float piston, float lantern)
        {
            HasReturnAnchor = true;
            ReturnScene = scene;
            ReturnPrinterId = printerId;
            ReturnPosition = position;
            ReturnRotation = rotation;
            ReturnCameraYaw = cameraYaw;
            ReturnCheckpointId = checkpointId;
            ReturnCheckpointScene = checkpointScene;
            ReturnCheckpointPosition = checkpointPosition;
            ReturnSpawnPosition = spawnPosition;
            ReturnHp = hp;
            ReturnPosture = posture;
            ReturnFocus = focus;
            ReturnQuickDrawCooldown = quickDraw;
            ReturnPistonCooldown = piston;
            ReturnLanternCooldown = lantern;
        }

        public void ClearReturnAnchor()
        {
            HasReturnAnchor = false;
            ReturnScene = null;
            ReturnPrinterId = null;
        }

        void ResetHomeBaseState()
        {
            ScrapWallet = 0;
            ScrapEarned = 0;
            PrinterTier = 0;
            CasterTier = 0;
            _ownedAbilities.Clear();
            _abilityLevels.Clear();
            for (int i = 0; i < _equippedSlots.Length; i++)
                _equippedSlots[i] = null;
            _defeatedSectors.Clear();
            ClearReturnAnchor();
            HasStoredResources = false;
            StoredMana = 0f;
            StoredStamina = 0f;
            WalletChanged?.Invoke();
        }

        public HomeBaseSnapshot CaptureHomeBaseState()
        {
            var snap = new HomeBaseSnapshot();
            snap.xp = Xp;
            snap.level = Level;
            snap.wallet = ScrapWallet;
            snap.earned = ScrapEarned;
            snap.printerTier = PrinterTier;
            snap.casterTier = CasterTier;
            snap.charges = RefinementCharges;
            snap.signature = SignatureAbility;
            snap.abilities = _ownedAbilities.ToArray();
            snap.levels = new int[_ownedAbilities.Count];
            for (int i = 0; i < _ownedAbilities.Count; i++)
                snap.levels[i] = AbilityLevel(_ownedAbilities[i]);
            snap.finalPatrolHealed = FinalPatrolHealed;
            snap.clearedSquads = new string[_clearedSquads.Count];
            _clearedSquads.CopyTo(snap.clearedSquads);
            return snap;
        }

        public void RestoreHomeBaseState(HomeBaseSnapshot snap)
        {
            if (snap == null)
                return;
            Xp = snap.xp;
            Level = snap.level;
            ScrapWallet = snap.wallet;
            ScrapEarned = snap.earned;
            PrinterTier = snap.printerTier;
            CasterTier = snap.casterTier;
            RefinementCharges = snap.charges;
            SignatureAbility = snap.signature;
            _ownedAbilities.Clear();
            _abilityLevels.Clear();
            if (snap.signature == "LanternExchange")
                SignatureAbility = null;
            if (snap.abilities != null)
            {
                for (int i = 0; i < snap.abilities.Length; i++)
                {
                    if (snap.abilities[i] == "LanternExchange")
                        continue;
                    _ownedAbilities.Add(snap.abilities[i]);
                    int level = snap.levels != null && i < snap.levels.Length ? snap.levels[i] : 1;
                    _abilityLevels[snap.abilities[i]] = level;
                }
            }
            if (string.IsNullOrEmpty(SignatureAbility) && _ownedAbilities.Count > 0)
                SignatureAbility = _ownedAbilities[_ownedAbilities.Count - 1];
            for (int i = 1; i < _equippedSlots.Length; i++)
            {
                if (_equippedSlots[i] == "LanternExchange")
                    _equippedSlots[i] = null;
            }
            if (snap.finalPatrolHealed)
                FinalPatrolHealed = true;
            if (snap.clearedSquads != null)
            {
                for (int i = 0; i < snap.clearedSquads.Length; i++)
                    MarkSquadCleared(snap.clearedSquads[i]);
            }
            WalletChanged?.Invoke();
        }

        public bool CacheCollected(string cacheId) => _collectedCaches.Contains(cacheId);

        public void MarkSquadCleared(string squadId)
        {
            if (!string.IsNullOrEmpty(squadId))
                _clearedSquads.Add(squadId);
        }

        public bool TryCreditSquadClear(string squadId, int bonus)
        {
            if (string.IsNullOrEmpty(squadId) || !_clearedSquads.Add(squadId))
                return false;
            if (bonus > 0)
                AddXp(bonus);
            return true;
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

        public void MarkFinalPatrolHealed()
        {
            FinalPatrolHealed = true;
        }

        public void MarkConductorDefeated()
        {
            ConductorDefeated = true;
        }

        public void MarkSector1BossDefeated()
        {
            Sector1BossDefeated = true;
        }

        public void MarkSector2BossDefeated()
        {
            Sector2BossDefeated = true;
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

    [System.Serializable]
    public class HomeBaseSnapshot
    {
        public int xp;
        public int level;
        public int wallet;
        public int earned;
        public int printerTier;
        public int casterTier;
        public int charges;
        public string signature;
        public string[] abilities;
        public int[] levels;
        public bool finalPatrolHealed;
        public string[] clearedSquads;
    }
}
