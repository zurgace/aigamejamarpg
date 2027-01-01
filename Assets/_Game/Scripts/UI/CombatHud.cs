using Game.Combat;
using Game.Enemies;
using Game.Player;
using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// Prototype HUD drawn with IMGUI so the greybox works before uGUI/TMP wiring.
    /// </summary>
    public class CombatHud : MonoBehaviour
    {
        [SerializeField] PlayerVitals player;
        [SerializeField] KatanaCombatController combat;
        [SerializeField] ThirdPersonPlayerController motor;
        string _levelToast;
        float _levelToastUntil;
        int _walletBefore = -1;
        int _walletGain;
        float _walletGainUntil;
        readonly System.Collections.Generic.Queue<string> _queuedToasts = new System.Collections.Generic.Queue<string>();

        void OnEnable()
        {
            Game.Flow.RunState.OnLevelUp += HandleLevelUp;
        }

        void OnDisable()
        {
            Game.Flow.RunState.OnLevelUp -= HandleLevelUp;
        }

        void HandleLevelUp(int level)
        {
            string toast = level == 3 ? "Level 3 — Closing Current. Light ×4."
                : level == 4 ? "Level 4 — Anvil Rise. Hold Heavy, then release."
                : level == 5 ? "Level 5 — Crosswind Pair and Drop Anchor. Air attacks unlocked."
                : level == 6 ? "Level 6 — Backcurrent. Light after a perfect parry."
                : "Level " + level;
            if (Game.Flow.GearTearSequence.IsPlaying)
                _queuedToasts.Enqueue(toast);
            else
                ShowToast(toast);
        }

        void ShowToast(string toast)
        {
            _levelToast = toast;
            _levelToastUntil = Time.unscaledTime + 3.2f;
        }

        public static void ShowPrompt(string toast)
        {
            var hud = FindAnyObjectByType<CombatHud>();
            hud?.ShowToast(toast);
        }

        void Update()
        {
            if (_queuedToasts.Count > 0 && !Game.Flow.GearTearSequence.IsPlaying && Time.unscaledTime >= _levelToastUntil)
                ShowToast(_queuedToasts.Dequeue());
        }

        public void Configure(PlayerVitals vitals, KatanaCombatController combatController, ThirdPersonPlayerController controller)
        {
            player = vitals;
            combat = combatController;
            motor = controller;
        }

        void Awake()
        {
            if (player == null)
                player = FindAnyObjectByType<PlayerVitals>();
            if (combat == null)
                combat = FindAnyObjectByType<KatanaCombatController>();
            if (motor == null)
                motor = FindAnyObjectByType<ThirdPersonPlayerController>();
        }

        void OnGUI()
        {
            const int width = 340;
            GUI.Box(new Rect(16, 16, width, 228), "Prototype");

            if (player != null)
            {
                Color hpColor = new Color(0.75f, 0.2f, 0.22f);
                var miyako = FindMiyako();
                if (Game.Flow.CurseCueSettings.TemporaryLethalFlash && miyako != null && miyako.LethalHealWarning && Mathf.PingPong(Time.unscaledTime * 4f, 1f) > 0.45f)
                    hpColor = new Color(0.714f, 1f, 0.231f);
                DrawBar(28, 44, width - 24, 16, player.Hp / Mathf.Max(1f, player.MaxHp), hpColor, $"HP {player.Hp:0}/{player.MaxHp:0}");
                DrawCursePips(28, 62, player.CurseStacks);
                DrawBar(28, 78, width - 24, 16, player.Posture / Mathf.Max(1f, player.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {player.Posture:0}/{player.MaxPosture:0}");
                var resources = player.GetComponent<Game.Player.PlayerResources>();
                if (resources != null)
                {
                    Color mana = resources.ManaFlashing ? Color.white : resources.Tuning().manaColor;
                    DrawBar(28, 96, width - 24, 16, resources.Mana / Mathf.Max(1f, resources.MaxMana), mana, $"MANA {resources.Mana:0}/{resources.MaxMana:0}");
                    float staminaAlpha = resources.StaminaAlpha(motor != null && motor.IsGrounded);
                    Color stamina = resources.Tuning().staminaColor;
                    stamina.a = staminaAlpha;
                    DrawBar(28, 114, width - 24, 16, resources.Stamina / Mathf.Max(1f, resources.MaxStamina), stamina, $"STA {resources.Stamina:0}/{resources.MaxStamina:0}");
                }
                var progress = Game.Flow.RunState.Ensure();
                if (_walletBefore < 0)
                    _walletBefore = progress.ScrapWallet;
                else if (progress.ScrapWallet > _walletBefore)
                {
                    _walletGain = progress.ScrapWallet - _walletBefore;
                    _walletGainUntil = Time.unscaledTime + 1f;
                    _walletBefore = progress.ScrapWallet;
                }
                else
                    _walletBefore = progress.ScrapWallet;
                string wallet = $"Lv {progress.Level}   XP {progress.Xp}   Scrap wallet {progress.ScrapWallet}";
                if (_walletGain > 0 && Time.unscaledTime < _walletGainUntil)
                    wallet += "  +" + _walletGain;
                GUI.Label(new Rect(28, 132, width - 24, 20), wallet);
                if (!string.IsNullOrEmpty(_levelToast) && Time.unscaledTime < _levelToastUntil)
                    GUI.Label(new Rect(Screen.width * 0.5f - 220, 84, 440, 28), _levelToast);
                if (combat != null && combat.RiposteWindowOpen)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 168, 240, 24), "BACKCURRENT");
                if (player.IsStaggered)
                    GUI.Label(new Rect(28, 152, width - 24, 20), "STAGGERED");
            }

            if (motor != null)
            {
                string state = motor.IsWallRunning ? "Wall-run" : motor.IsDashing ? "Dash" : motor.IsGrounded ? "Ground" : "Air";
                GUI.Label(new Rect(28, 172, width - 24, 20), $"{state}  air-dash {motor.AirDashChargesRemaining}");
            }

            if (combat != null)
            {
                GUI.Label(new Rect(28, 192, width - 24, 20), combat.LastCombatEvent);
                var runAbility = Game.Flow.RunState.Instance;
                if (runAbility != null && runAbility.SignatureAbility == "LanternExchange")
                    GUI.Label(new Rect(28, 208, width - 24, 20), "Lantern Exchange");
                if (combat.DeathblowPromptVisible)
                {
                    var style = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
                    GUI.Label(new Rect(Screen.width * 0.5f - 160, Screen.height * 0.72f, 320, 36), "DEATHBLOW  [E / RB]", style);
                }
            }

            var dummy = FindAnyObjectByType<TestDummyEnemy>();
            if (dummy != null && dummy.IsAlive)
            {
                float x = Screen.width - 296;
                GUI.Box(new Rect(x, 16, 280, 92), "Test Dummy");
                DrawBar(x + 12, 44, 256, 16, dummy.Hp / Mathf.Max(1f, dummy.MaxHp), new Color(0.75f, 0.2f, 0.22f), $"HP {dummy.Hp:0}/{dummy.MaxHp:0}");
                DrawBar(x + 12, 68, 256, 16, dummy.Posture / Mathf.Max(1f, dummy.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {dummy.Posture:0}/{dummy.MaxPosture:0}");
                if (dummy.CurrentTelegraph == TelegraphKind.WhiteParryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 80, 240, 28), "WHITE  —  PARRY");
                else if (dummy.CurrentTelegraph == TelegraphKind.RedUnparryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 80, 240, 28), "RED  —  DODGE / JUMP");
            }

            var bosses = CombatRegistry.BossHuds;
            for (int i = 0; i < bosses.Count; i++)
            {
                var boss = bosses[i];
                if (!CombatRegistry.IsLive(boss) || !boss.IsAlive)
                    continue;
                DrawBoss(boss);
                break;
            }

            var squads = FindObjectsByType<SquadTrigger>();
            float squadY = 250f;
            foreach (var squad in squads)
            {
                if (squad == null || squad.Director == null)
                    continue;
                GUI.Label(new Rect(16, squadY, 520, 20), squad.Director.Hint ?? squad.Director.SquadId);
                squadY += 18f;
            }

            GUI.Label(new Rect(16, Screen.height - 72, 720, 56),
                "WASD move  Mouse/RS look  Space jump  Shift dash  Ctrl sprint\nLMB light  RMB heavy  Q/LB parry  E/RB deathblow  MMB/R3 lock-on");
        }

        static void DrawBoss(IBossHud boss)
        {
            float x = Screen.width - 296;
            GUI.Box(new Rect(x, 116, 280, 118), $"{boss.DisplayName}  P{boss.Phase}  seg {boss.Segment}");
            DrawBar(x + 12, 144, 256, 16, boss.Hp / Mathf.Max(1f, boss.MaxHp), new Color(0.75f, 0.2f, 0.22f), $"HP {boss.Hp:0}/{boss.MaxHp:0}");
            DrawBar(x + 12, 168, 256, 16, boss.Posture / Mathf.Max(1f, boss.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {boss.Posture:0}/{boss.MaxPosture:0}");
            GUI.Label(new Rect(x + 12, 190, 256, 20), $"Perfect streak {boss.PerfectParryCount}/3");
            if (!string.IsNullOrEmpty(boss.LastBanter))
                GUI.Label(new Rect(x + 12, 208, 256, 20), Game.Flow.Banter.Format(boss.LastBanter));
            if (boss.NameplateVisible)
            {
                string plate = string.IsNullOrEmpty(boss.NameplateSuffix) || boss.NameplateSuffix == boss.DisplayName
                    ? boss.NameplateSuffix
                    : boss.DisplayName + " — " + boss.NameplateSuffix;
                if (boss.NameplateSuffix == "Heptarch Engine")
                    plate = boss.NameplateSuffix;
                GUI.Label(new Rect(Screen.width * 0.5f - 160, 48, 320, 28), plate);
            }
            if (boss.SpectacleActive && !string.IsNullOrEmpty(boss.SpectaclePrompt))
                GUI.Label(new Rect(Screen.width * 0.5f - 160, 140, 320, 36), boss.SpectaclePrompt);
            else if (boss.CurrentTelegraph == TelegraphKind.WhiteParryable)
                GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "WHITE  —  PARRY");
            else if (boss.CurrentTelegraph == TelegraphKind.RedUnparryable)
                GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "RED  —  DODGE / JUMP");
            else if (boss.CurrentTelegraph == TelegraphKind.HealGlow)
                GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "JADE  —  INTERRUPT");
        }

        static Game.Bosses.MiyakoBossController FindMiyako()
        {
            var bosses = CombatRegistry.BossHuds;
            for (int i = 0; i < bosses.Count; i++)
            {
                if (bosses[i] is Game.Bosses.MiyakoBossController miyako && CombatRegistry.IsLive(miyako))
                    return miyako;
            }
            return null;
        }

        static void DrawCursePips(float x, float y, int stacks)
        {
            Color old = GUI.color;
            for (int i = 0; i < 3; i++)
            {
                GUI.color = i < stacks ? new Color(0.714f, 1f, 0.231f) : new Color(0.22f, 0.24f, 0.22f);
                GUI.DrawTexture(new Rect(x + i * 18f, y, 14f, 12f), Texture2D.whiteTexture);
            }
            GUI.color = old;
        }

        static void DrawBar(float x, float y, float w, float h, float fill, Color color, string label)
        {
            GUI.Box(new Rect(x, y, w, h), GUIContent.none);
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x + 1, y + 1, (w - 2) * Mathf.Clamp01(fill), h - 2), Texture2D.whiteTexture);
            GUI.color = old;
            GUI.Label(new Rect(x + 4, y - 1, w, h + 2), label);
        }
    }
}
