using System;
using System.Reflection;
using Game.Combat;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class WeaponSwingVfxTests
    {
        static readonly Vector3 Eye = new Vector3(0.5f, 1.5f, -4f);

        static void Run(SwingVfxGeometry fx, SwingArcPlayer player, float seconds)
        {
            const float dt = 1f / 60f;
            for (float t = 0f; t < seconds; t += dt)
            {
                fx.Tick(dt);
                player.Advance(dt, Vector3.zero, Quaternion.identity);
            }
        }

        [Test]
        public void EveryHeroSwingDrawsAndThenClears()
        {
            foreach (HeroSwingKind kind in Enum.GetValues(typeof(HeroSwingKind)))
            {
                var swing = new HeroSwing { Kind = kind, HitTime = 0.1f, ActiveTime = 0.08f };
                var fx = new SwingVfxGeometry();
                var player = new SwingArcPlayer(fx);
                float duration = HeroSwingMoves.Duration(swing);
                player.Play(HeroSwingMoves.Arc(kind), HeroSwingMoves.Style(kind), swing.HitTime, duration);
                Run(fx, player, 0.1f + duration * 0.4f);
                fx.Build(Eye, true);
                Assert.Greater(fx.Glow.Indices.Count, 0, kind + " glow");
                Assert.Greater(fx.Warp.Indices.Count, 0, kind + " warp");
                Assert.AreEqual(fx.Glow.Positions.Count, fx.Glow.Colors.Count);
                Assert.AreEqual(fx.Glow.Positions.Count, fx.Glow.Uvs.Count);
                Assert.AreEqual(fx.Glow.Positions.Count, fx.Glow.Extra.Count);
                foreach (var p in fx.Glow.Positions)
                    Assert.IsFalse(float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z), kind.ToString());
                foreach (int i in fx.Glow.Indices)
                    Assert.Less(i, fx.Glow.Positions.Count);

                Run(fx, player, 1.5f);
                Assert.IsFalse(fx.IsVisible, kind + " should fade out");
            }
        }

        [Test]
        public void HeroSwingColoursAvoidTelegraphWhiteAndRed()
        {
            foreach (HeroSwingKind kind in Enum.GetValues(typeof(HeroSwingKind)))
            {
                var style = HeroSwingMoves.Style(kind);
                foreach (var c in new[] { style.primary, style.secondary, style.laser })
                {
                    Color.RGBToHSV(c, out float h, out float s, out _);
                    Assert.Greater(s, 0.25f, kind + " is too close to white");
                    bool red = (h < 0.05f || h > 0.95f) && s > 0.5f;
                    Assert.IsFalse(red, kind + " is too close to red");
                }
            }
        }

        [Test]
        public void TrackedSwingFillsGapsAndBreaksOnTeleport()
        {
            var fx = new SwingVfxGeometry();
            fx.Begin(Vector3.zero, Vector3.right, SwingVfxStyle.Light);
            fx.Tick(0.02f);
            fx.PushSmooth(Vector3.zero, Vector3.forward, 0.02f);
            fx.Build(Eye, false);
            Assert.AreEqual(1, fx.StrokeCount);
            Assert.Greater(fx.Glow.Positions.Count, 100);
            Assert.AreEqual(0, fx.Warp.Indices.Count);
            fx.PushSmooth(Vector3.one * 20f, Vector3.one * 21f, 0.02f);
            Assert.AreEqual(2, fx.StrokeCount);
            fx.Clear();
            Assert.IsFalse(fx.IsVisible);
        }

        [Test]
        public void SwingKindsMatchCombatMoves()
        {
            var moves = typeof(KatanaCombatController).GetNestedType("HeroMove", BindingFlags.NonPublic);
            Assert.IsNotNull(moves);
            foreach (var name in Enum.GetNames(moves))
                Assert.AreEqual(name, ((HeroSwingKind)(int)Enum.Parse(moves, name)).ToString());
        }

        [Test]
        public void SwingMaterialsShipInResources()
        {
            var glow = Resources.Load<Material>("VFX/WeaponSwingGlow");
            var warp = Resources.Load<Material>("VFX/WeaponSwingWarp");
            Assert.IsNotNull(glow);
            Assert.IsNotNull(warp);
            Assert.AreEqual("Game/VFX/WeaponSwingGlow", glow.shader.name);
            Assert.AreEqual("Game/VFX/WeaponSwingWarp", warp.shader.name);
        }
    }
}
