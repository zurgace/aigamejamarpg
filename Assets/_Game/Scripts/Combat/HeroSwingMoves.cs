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
    /// </summary>
    public static class HeroSwingMoves
    {
        const float Inner = 0.45f;
        const float Outer = 1.55f;

        static readonly Color Cyan = new Color(0.2f, 0.95f, 1f);

        public static float Duration(HeroSwing swing)
        {
            if (swing.Kind == HeroSwingKind.Plunge)
                return 0.4f;
            float extra = swing.Kind == HeroSwingKind.CommandSweep ? 0.16f : 0.1f;
            return Mathf.Clamp(swing.ActiveTime + extra, 0.14f, 0.3f);
        }

        public static SwingArc Arc(HeroSwingKind kind)
        {
            switch (kind)
            {
                case HeroSwingKind.Light1: return SwingArc.Sweep(18f, -85f, 80f, Inner, Outer);
                case HeroSwingKind.Light2: return SwingArc.Sweep(-22f, 80f, -85f, Inner, Outer);
                case HeroSwingKind.Light3: return SwingArc.Sweep(62f, 85f, -60f, Inner, Outer + 0.2f);
                case HeroSwingKind.Light4: return SwingArc.Sweep(35f, 110f, -110f, Inner, Outer + 0.3f);
                case HeroSwingKind.AirLight1: return SwingArc.Sweep(25f, -85f, 80f, Inner, Outer);
                case HeroSwingKind.AirLight2: return SwingArc.Sweep(-25f, 80f, -85f, Inner, Outer);
                case HeroSwingKind.Heavy: return SwingArc.Sweep(78f, -55f, 100f, Inner, Outer + 0.35f);
                case HeroSwingKind.ChargedHeavy: return SwingArc.Sweep(70f, -60f, 115f, Inner, Outer + 0.5f);
                case HeroSwingKind.Plunge: return SwingArc.Sweep(90f, 70f, -70f, Inner, Outer);
                case HeroSwingKind.PlungeLand:
                {
                    var arc = SwingArc.Sweep(0f, -170f, 170f, 0.9f, 2.3f);
                    arc.center = new Vector3(0f, -0.65f, 0f);
                    return arc;
                }
                case HeroSwingKind.Riposte: return SwingArc.Thrust(1.1f, 1.1f);
                case HeroSwingKind.QuickDraw: return SwingArc.Sweep(8f, -100f, 100f, Inner, Outer + 0.6f);
                case HeroSwingKind.Deathblow: return SwingArc.Sweep(55f, 95f, -70f, Inner, Outer + 0.4f);
                case HeroSwingKind.CommandSweep: return SwingArc.Sweep(10f, -80f, 80f, 1.0f, 3.2f);
                case HeroSwingKind.FoldstepDraw: return SwingArc.Sweep(12f, -70f, 70f, Inner, Outer + 0.3f);
                default: return SwingArc.Thrust(1.4f, 1.4f);
            }
        }

        public static SwingVfxStyle Style(HeroSwingKind kind)
        {
            switch (kind)
            {
                case HeroSwingKind.Light3:
                case HeroSwingKind.Light4:
                {
                    var style = SwingVfxStyle.Light;
                    style.strength = 1.2f;
                    style.trailLife = 0.28f;
                    return style;
                }
                case HeroSwingKind.Heavy:
                case HeroSwingKind.Plunge:
                case HeroSwingKind.PlungeLand:
                case HeroSwingKind.QuickDraw:
                    return SwingVfxStyle.Heavy;
                case HeroSwingKind.ChargedHeavy:
                case HeroSwingKind.Deathblow:
                    return SwingVfxStyle.Charged;
                // Signature moves take the source girl's palette with cyan traces.
                case HeroSwingKind.CommandSweep:
                    return SwingVfxStyle.Make(new Color(0.85f, 0.55f, 0.22f), new Color(0.5f, 0.3f, 0.12f), Cyan, 1.5f, 0.36f);
                case HeroSwingKind.FoldstepDraw:
                    return SwingVfxStyle.Make(new Color(0.32f, 0.38f, 0.95f), new Color(0.2f, 0.22f, 0.55f), Cyan, 1.2f, 0.26f);
                case HeroSwingKind.SecondStep:
                case HeroSwingKind.SecondStepEcho:
                    return SwingVfxStyle.Make(new Color(0.7f, 0.48f, 0.6f), new Color(0.42f, 0.22f, 0.45f), Cyan, 1.1f, 0.3f);
                default:
                    return SwingVfxStyle.Light;
            }
        }
    }
}
