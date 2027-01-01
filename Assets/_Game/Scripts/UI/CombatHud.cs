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
            const int width = 280;
            GUI.Box(new Rect(16, 16, width, 168), "Prototype");

            if (player != null)
            {
                DrawBar(28, 44, width - 24, 16, player.Hp / Mathf.Max(1f, player.MaxHp), new Color(0.75f, 0.2f, 0.22f), $"HP {player.Hp:0}/{player.MaxHp:0}");
                DrawBar(28, 68, width - 24, 16, player.Posture / Mathf.Max(1f, player.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {player.Posture:0}/{player.MaxPosture:0}");
                var progress = Game.Flow.RunState.Ensure();
                GUI.Label(new Rect(28, 90, width - 24, 20), $"Lv {progress.Level}  XP {progress.Xp}  Scrap {progress.Scrap}");
                if (player.IsStaggered)
                    GUI.Label(new Rect(28, 110, width - 24, 20), "STAGGERED");
            }

            if (motor != null)
            {
                string state = motor.IsWallRunning ? "Wall-run" : motor.IsDashing ? "Dash" : motor.IsGrounded ? "Ground" : "Air";
                GUI.Label(new Rect(28, 130, width - 24, 20), $"{state}  air-dash {motor.AirDashChargesRemaining}");
            }

            if (combat != null)
            {
                GUI.Label(new Rect(28, 150, width - 24, 20), combat.LastCombatEvent);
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

            var boss = FindAnyObjectByType<Game.Bosses.DuelistBossController>();
            if (boss != null && boss.IsAlive)
            {
                float x = Screen.width - 296;
                GUI.Box(new Rect(x, 116, 280, 118), $"{boss.DisplayName}  P{boss.Phase}  seg {boss.Segment}");
                DrawBar(x + 12, 144, 256, 16, boss.Hp / Mathf.Max(1f, boss.MaxHp), new Color(0.75f, 0.2f, 0.22f), $"HP {boss.Hp:0}/{boss.MaxHp:0}");
                DrawBar(x + 12, 168, 256, 16, boss.Posture / Mathf.Max(1f, boss.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {boss.Posture:0}/{boss.MaxPosture:0}");
                GUI.Label(new Rect(x + 12, 190, 256, 20), $"Perfect streak {boss.PerfectParryCount}/3");
                if (!string.IsNullOrEmpty(boss.LastBanter))
                    GUI.Label(new Rect(x + 12, 208, 256, 20), Game.Flow.Banter.Format(boss.LastBanter));
                if (boss.NameplateVisible)
                    GUI.Label(new Rect(Screen.width * 0.5f - 160, 48, 320, 28), $"{boss.DisplayName} — Sector 1");
                if (boss.CurrentTelegraph == TelegraphKind.WhiteParryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "WHITE  —  PARRY");
                else if (boss.CurrentTelegraph == TelegraphKind.RedUnparryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "RED  —  DODGE / JUMP");
            }

            var conductor = FindAnyObjectByType<Game.Bosses.ConductorBossController>();
            if (conductor != null && conductor.IsAlive)
            {
                float x = Screen.width - 296;
                GUI.Box(new Rect(x, 116, 280, 118), $"{conductor.DisplayName}  P{conductor.Phase}  seg {conductor.Segment}");
                DrawBar(x + 12, 144, 256, 16, conductor.Hp / Mathf.Max(1f, conductor.MaxHp), new Color(0.75f, 0.2f, 0.22f), $"HP {conductor.Hp:0}/{conductor.MaxHp:0}");
                DrawBar(x + 12, 168, 256, 16, conductor.Posture / Mathf.Max(1f, conductor.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {conductor.Posture:0}/{conductor.MaxPosture:0}");
                GUI.Label(new Rect(x + 12, 190, 256, 20), $"Perfect streak {conductor.PerfectParryCount}/3");
                if (!string.IsNullOrEmpty(conductor.LastBanter))
                    GUI.Label(new Rect(x + 12, 208, 256, 20), Game.Flow.Banter.Format(conductor.LastBanter));
                if (conductor.NameplateVisible)
                    GUI.Label(new Rect(Screen.width * 0.5f - 160, 48, 320, 28), $"{conductor.DisplayName} — Sector 3");
                if (conductor.SpectacleActive)
                    GUI.Label(new Rect(Screen.width * 0.5f - 160, 140, 320, 36), "PARRY  —  GIANT PUNCH");
                else if (conductor.CurrentTelegraph == TelegraphKind.WhiteParryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "WHITE  —  PARRY");
                else if (conductor.CurrentTelegraph == TelegraphKind.RedUnparryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "RED  —  DODGE / JUMP");
            }

            var heptarch = FindAnyObjectByType<Game.Bosses.HeptarchBossController>();
            if (heptarch != null && heptarch.IsAlive)
            {
                float x = Screen.width - 296;
                GUI.Box(new Rect(x, 116, 280, 118), $"{heptarch.DisplayName}  P{heptarch.Phase}  seg {heptarch.Segment}");
                DrawBar(x + 12, 144, 256, 16, heptarch.Hp / Mathf.Max(1f, heptarch.MaxHp), new Color(0.75f, 0.2f, 0.22f), $"HP {heptarch.Hp:0}/{heptarch.MaxHp:0}");
                DrawBar(x + 12, 168, 256, 16, heptarch.Posture / Mathf.Max(1f, heptarch.MaxPosture), new Color(0.85f, 0.7f, 0.2f), $"Posture {heptarch.Posture:0}/{heptarch.MaxPosture:0}");
                GUI.Label(new Rect(x + 12, 190, 256, 20), $"Perfect streak {heptarch.PerfectParryCount}/3");
                if (!string.IsNullOrEmpty(heptarch.LastBanter))
                    GUI.Label(new Rect(x + 12, 208, 256, 20), Game.Flow.Banter.Format(heptarch.LastBanter));
                if (heptarch.NameplateVisible)
                    GUI.Label(new Rect(Screen.width * 0.5f - 160, 48, 320, 28), "Heptarch Engine");
                if (heptarch.SpectacleActive)
                    GUI.Label(new Rect(Screen.width * 0.5f - 160, 140, 320, 36), "PARRY  —  OVERDRIVE PUNCH");
                else if (heptarch.CurrentTelegraph == TelegraphKind.WhiteParryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "WHITE  —  PARRY");
                else if (heptarch.CurrentTelegraph == TelegraphKind.RedUnparryable)
                    GUI.Label(new Rect(Screen.width * 0.5f - 120, 108, 240, 28), "RED  —  DODGE / JUMP");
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
