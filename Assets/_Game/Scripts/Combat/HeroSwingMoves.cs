using UnityEngine;

namespace Game.Combat
{
    public enum HeroSwingKind
    {
        // The first ten match KatanaCombatController's move order.
        Light1, Light2, Light3, Light4,
        Heavy, ChargedHeavy,
        AirLight1, AirLight2,
        Plunge, Riposte,
        PlungeLand, QuickDraw, Deathblow,
        CommandSweep, FoldstepDraw, SecondStep, SecondStepEcho
    }

    /// <summary>One katana swing announced by the hero's combat controller.</summary>
    public struct HeroSwing
    {
        public HeroSwingKind Kind;
        /// <summary>Seconds until the hit lands.</summary>
        public float HitTime;
        public float ActiveTime;
    }

    /// <summary>
    /// Procedural paths and colours for each hero swing, used while no swing clip drives the blade.
    /// Positive angles are on the hero's right. The first cut draws from the left hip.
    /// Arcs are tilted so they read from the camera behind the hero. Basic cuts stay
    /// inside the hit range (2.2 m light, 2.5 m heavy).
    /// </summary>
    public static class HeroSwingMoves
    {
        const float Inner = 0.6f;
        const float Outer = 1.75f;

        static readonly Color Cyan = new Color(0.2f, 0.95f, 1f);

        /// <summary>Blade held point-down in front of the hero during a plunge.</summary>
        public static readonly Vector3 PlungeBase = new Vector3(0.15f, 0.35f, 0.6f);
        public static readonly Vector3 PlungeTip = new Vector3(0.15f, -0.75f, 0.7f);

        public static float Duration(HeroSwing swing)
        {
            switch (swing.Kind)
            {
                case HeroSwingKind.QuickDraw:
                case HeroSwingKind.FoldstepDraw:
                case HeroSwingKind.PlungeLand:
                    return 0.16f;
                case HeroSwingKind.CommandSweep:
                                    return 0.28f;
                case HeroSwingKind.Heavy:
                case HeroSwingKind.ChargedHeavy:
                case HeroSwingKind.Deathblow:
                    return 0.26f;
                default:
                    return Mathf.Clamp(swing.ActiveTime + 0.12f, 0.18f, 0.24f);
            }
        }

        public static SwingArc Arc(HeroSwingKind kind)
        {
            switch (kind)
            {
                // Rising draw cut from the left hip, then a falling return cut.
                case HeroSwingKind.Light1: return SwingArc.Sweep(28f, -80f, 75f, Inner, Outer, 6f);
                case HeroSwingKind.Light2: return SwingArc.Sweep(14f, 80f, -80f, Inner, Outer, 12f);
                // Overhead finisher, then a wide closing cut.
                case HeroSwingKind.Light3: return SwingArc.Sweep(58f, 95f, -40f, Inner, Outer + 0.15f);
                case HeroSwingKind.Light4: return SwingArc.Sweep(26f, 105f, -105f, Inner, Outer + 0.2f, 10f);
                // The air pair crosses in an X.
                case HeroSwingKind.AirLight1: return SwingArc.Sweep(-38f, -75f, 70f, Inner, Outer);
                case HeroSwingKind.AirLight2: return SwingArc.Sweep(38f, 75f, -70f, Inner, Outer);
                case HeroSwingKind.Heavy: return SwingArc.Sweep(55f, -35f, 105f, Inner, Outer + 0.35f);
                case HeroSwingKind.ChargedHeavy: return SwingArc.Sweep(50f, -35f, 120f, Inner, Outer + 0.5f);
                case HeroSwingKind.Plunge: return SwingArc.Sweep(70f, 70f, -60f, Inner, Outer);
                case HeroSwingKind.PlungeLand:
                {
                    var arc = SwingArc.Sweep(0f, -175f, 175f, 1.1f, 2.4f);
                    arc.center = new Vector3(0f, -0.7f, 0f);
                    return arc;
                }
                case HeroSwingKind.Riposte: return SwingArc.Thrust(1.2f, 1.0f);
                case HeroSwingKind.QuickDraw: return SwingArc.Sweep(10f, -100f, 100f, Inner, Outer + 0.5f, 12f);
                case HeroSwingKind.Deathblow: return SwingArc.Sweep(50f, 100f, -38f, Inner, Outer + 0.4f);
                case HeroSwingKind.CommandSweep: return SwingArc.Sweep(12f, -80f, 80f, 1.4f, 3.2f, 8f);
                case HeroSwingKind.FoldstepDraw: return SwingArc.Sweep(16f, -70f, 70f, Inner, Outer + 0.2f, 10f);
                default: return SwingArc.Thrust(1.5f, 1.2f);
            }
        }

        public static SwingVfxStyle Style(HeroSwingKind kind)
        {
            switch (kind)
            {
                case HeroSwingKind.AirLight1:
                case HeroSwingKind.AirLight2:
                    return Weighted(SwingVfxStyle.Light, 0.9f, 0.2f);
                case HeroSwingKind.Light3:
                    return Weighted(SwingVfxStyle.Light, 1.2f, 0.26f);
                case HeroSwingKind.Light4:
                    return Weighted(SwingVfxStyle.Light, 1.3f, 0.28f);
                case HeroSwingKind.Riposte:
                    return Weighted(SwingVfxStyle.Light, 1.25f, 0.26f);
                case HeroSwingKind.Heavy:
                case HeroSwingKind.PlungeLand:
                    // Lasts long enough for the whole ring to show at once.
                    return Weighted(SwingVfxStyle.Heavy, 1.4f, 0.42f);
                case HeroSwingKind.Plunge:
                case HeroSwingKind.QuickDraw:
                    return SwingVfxStyle.Heavy;
                case HeroSwingKind.ChargedHeavy:
                case HeroSwingKind.Deathblow:
                    return SwingVfxStyle.Charged;
                // Signature moves take the source girl's palette with cyan traces.
                case HeroSwingKind.CommandSweep:
                    return SwingVfxStyle.Make(new Color(0.85f, 0.55f, 0.22f), new Color(0.5f, 0.3f, 0.12f), Cyan, 1.5f, 0.34f);
                case HeroSwingKind.FoldstepDraw:
                    return SwingVfxStyle.Make(new Color(0.32f, 0.38f, 0.95f), new Color(0.2f, 0.22f, 0.55f), Cyan, 1.2f, 0.26f);
                case HeroSwingKind.SecondStep:
                    return SwingVfxStyle.Make(new Color(0.7f, 0.48f, 0.6f), new Color(0.42f, 0.22f, 0.45f), Cyan, 1.2f, 0.28f);
                case HeroSwingKind.SecondStepEcho:
                    return SwingVfxStyle.Make(new Color(0.7f, 0.48f, 0.6f), new Color(0.42f, 0.22f, 0.45f), Cyan, 0.9f, 0.28f);
                default:
                    return SwingVfxStyle.Light;
            }
        }

        static SwingVfxStyle Weighted(SwingVfxStyle style, float strength, float life)
        {
            style.strength = strength;
            style.trailLife = life;
            return style;
        }
    }
}
