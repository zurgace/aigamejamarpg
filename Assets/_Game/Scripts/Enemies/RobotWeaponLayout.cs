using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    public enum WeaponFinish
    {
        Body,
        Trim,
        Glow
    }

    /// <summary>One box of a placeholder weapon, in weapon space (+Z toward the tip).</summary>
    public struct WeaponPart
    {
        public Vector3 Center;
        public Vector3 Size;
        public Quaternion Rotation;
        public WeaponFinish Finish;
    }

    /// <summary>
    /// Placeholder shapes for the Gunner's Longspur Projector, the Lancer's Returnwheel and the
    /// Striker's two-handed sword grip,
    /// after docs/design/robot-arsenal-spec.md. The origin is where the right hand holds it.
    /// </summary>
    public static class RobotWeaponLayout
    {
        /// <summary>Distance along +Z from the right hand to the left hand on the rifle.</summary>
        public const float RifleForegrip = 0.26f;
        public static readonly Vector3 RifleMuzzle = new Vector3(0f, 0.07f, 0.72f);
        /// <summary>Distance along the sword grip from the right fist, at the origin, back to the left fist.</summary>
        public const float SwordGripSpacing = 0.11f;
        /// <summary>Where the glowing blade begins ahead of the right fist.</summary>
        public const float SwordBladeStart = 0.08f;
        public const float SwordLength = 1.35f;
        public const float RingRadius = 0.33f;
        /// <summary>Centre of the ring, which lies in the weapon's XZ plane.</summary>
        public static readonly Vector3 RingCenter = new Vector3(0f, 0f, RingRadius);

        public static Color IdleColor(RobotKind kind)
        {
            switch (kind)
            {
                case RobotKind.Lancer: return new Color(0.910f, 0.765f, 0.353f); // #E8C35A
                case RobotKind.Gunner: return new Color(0.145f, 0.682f, 0.961f); // #25AEF5
                default: return new Color(0.122f, 0.780f, 0.604f); // #1FC79A
            }
        }

        public static Color TrimColor(RobotKind kind)
        {
            return kind == RobotKind.Gunner ? new Color(0.42f, 0.11f, 0.13f) : new Color(0.55f, 0.44f, 0.2f);
        }

        public static readonly Color BodyColor = new Color(0.16f, 0.17f, 0.19f);

        public static List<WeaponPart> Build(RobotKind kind)
        {
            var parts = new List<WeaponPart>();
            if (kind == RobotKind.Gunner)
                Rifle(parts);
            else if (kind == RobotKind.Lancer)
                Ring(parts);
            else if (kind == RobotKind.Striker)
                SwordGrip(parts);
            return parts;
        }

        static void Box(List<WeaponPart> parts, WeaponFinish finish, Vector3 center, Vector3 size)
        {
            parts.Add(new WeaponPart { Center = center, Size = size, Rotation = Quaternion.identity, Finish = finish });
        }

        static void Rifle(List<WeaponPart> p)
        {
            Box(p, WeaponFinish.Body, new Vector3(0f, 0f, 0f), new Vector3(0.05f, 0.13f, 0.06f));          // grip
            Box(p, WeaponFinish.Body, new Vector3(0f, 0.09f, 0.1f), new Vector3(0.08f, 0.11f, 0.5f));      // receiver
            Box(p, WeaponFinish.Trim, new Vector3(0f, 0.155f, 0.12f), new Vector3(0.09f, 0.04f, 0.56f));   // top shell
            Box(p, WeaponFinish.Trim, new Vector3(0f, 0.08f, -0.24f), new Vector3(0.06f, 0.1f, 0.2f));     // stock
            Box(p, WeaponFinish.Body, new Vector3(0f, 0.01f, RifleForegrip), new Vector3(0.05f, 0.1f, 0.06f));
            for (int i = 0; i < 3; i++)
                Box(p, WeaponFinish.Glow, new Vector3(0f, 0.09f, 0.08f + i * 0.09f), new Vector3(0.1f, 0.07f, 0.055f));
            // Open forked barrel.
            Box(p, WeaponFinish.Trim, new Vector3(0f, 0.13f, 0.53f), new Vector3(0.06f, 0.035f, 0.38f));
            Box(p, WeaponFinish.Body, new Vector3(0f, 0.02f, 0.51f), new Vector3(0.06f, 0.035f, 0.34f));
            Box(p, WeaponFinish.Glow, new Vector3(0f, 0.075f, 0.52f), new Vector3(0.025f, 0.025f, 0.34f));
        }

        // A flat two-handed grip. The arsenal spec rules out a cylindrical hilt and a crossguard.
        // The blade itself is the ShardlineEdge object SquadRobot creates.
        static void SwordGrip(List<WeaponPart> p)
        {
            Box(p, WeaponFinish.Body, new Vector3(0f, 0f, -0.04f), new Vector3(0.05f, 0.035f, 0.27f));
            Box(p, WeaponFinish.Trim, new Vector3(0f, 0f, 0.08f), new Vector3(0.07f, 0.045f, 0.05f));
            Box(p, WeaponFinish.Trim, new Vector3(0f, 0f, -0.18f), new Vector3(0.06f, 0.042f, 0.03f));
        }

        static void Ring(List<WeaponPart> p)
        {
            const int segments = 18;
            float step = 360f / segments;
            float length = 2f * Mathf.PI * RingRadius / segments;
            for (int i = 0; i < segments; i++)
            {
                // Leave one open gap opposite the grip.
                if (i == segments / 2)
                    continue;
                Quaternion around = Quaternion.AngleAxis(i * step, Vector3.up);
                Vector3 outward = around * Vector3.back;
                p.Add(new WeaponPart
                {
                    Center = RingCenter + outward * RingRadius,
                    Size = new Vector3(length * 1.05f, 0.035f, 0.06f),
                    Rotation = around,
                    Finish = i % 6 == 3 ? WeaponFinish.Trim : WeaponFinish.Body
                });
                p.Add(new WeaponPart
                {
                    Center = RingCenter + outward * (RingRadius + 0.04f),
                    Size = new Vector3(length * 1.1f, 0.02f, 0.025f),
                    Rotation = around,
                    Finish = WeaponFinish.Glow
                });
                if (i % 6 == 3)
                {
                    p.Add(new WeaponPart
                    {
                        Center = RingCenter + outward * (RingRadius - 0.06f),
                        Size = new Vector3(0.14f, 0.05f, 0.07f),
                        Rotation = around,
                        Finish = WeaponFinish.Trim
                    });
                }
            }
        }
    }
}
