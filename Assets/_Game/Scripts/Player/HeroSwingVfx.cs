using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Connects the hero's katana swings to <see cref="WeaponSwingVfx"/>.
    /// When a swing clip has drawn the blade, the effect follows that blade.
    /// Otherwise it plays a procedural arc timed to the hit.
    /// Reads the rig only. Clips, meshes and materials stay untouched.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class HeroSwingVfx : MonoBehaviour
    {
        // Katana_Hand in protagonist_rigged_hairslot.fbx: the tip is 0.72 m along the bone's -Y.
        static readonly Vector3 FallbackTip = new Vector3(0f, -0.72f, 0f);
        const float GuardFraction = 0.12f;
        const float ArcGlowLength = 0.8f;

        KatanaCombatController _combat;
        WeaponSwingVfx _fx;
        KatanaVisibility _visibility;
        Transform _bone;
        bool _fitted;
        bool _hasSwingClips;
        bool _waiting;
        HeroSwing _swing;
        float _waited;

        public static HeroSwingVfx Attach(KatanaCombatController combat)
        {
            var link = combat.GetComponent<HeroSwingVfx>();
            return link != null ? link : combat.gameObject.AddComponent<HeroSwingVfx>();
        }

        void Awake()
        {
            _combat = GetComponent<KatanaCombatController>();
            _fx = GetComponent<WeaponSwingVfx>();
            if (_fx == null)
                _fx = gameObject.AddComponent<WeaponSwingVfx>();
            _fx.owner = transform;
        }

        void OnEnable()
        {
            if (_combat == null)
                return;
            _combat.SwingStarted += OnSwing;
            _combat.SwingCancelled += OnCancelled;
        }

        void OnDisable()
        {
            if (_combat != null)
            {
                _combat.SwingStarted -= OnSwing;
                _combat.SwingCancelled -= OnCancelled;
            }
            _waiting = false;
            if (_fx != null)
                _fx.ClearImmediate();
        }

        void OnSwing(HeroSwing swing)
        {
            _swing = swing;
            _waited = 0f;
            _waiting = false;
            _fx.Stop();

            FindRig();
            if (_bone != null && _hasSwingClips && !BladeInHand() && swing.HitTime > 0.05f)
            {
                // Give a clip's draw event a moment to fire before choosing a path.
                _waiting = true;
                return;
            }
            Launch(swing.HitTime);
        }

        void OnCancelled(bool clear)
        {
            _waiting = false;
            if (clear)
                _fx.ClearImmediate();
            else
                _fx.Stop();
        }

        void LateUpdate()
        {
            if (!_waiting)
                return;
            _waited += Time.deltaTime;
            float left = _swing.HitTime - _waited;
            float lead = SwingArcPlayer.Lead(HeroSwingMoves.Duration(_swing));
            if (BladeInHand() || left <= lead || _waited >= 0.06f)
            {
                _waiting = false;
                Launch(Mathf.Max(0f, left));
            }
        }

        void Launch(float hitTime)
        {
            SwingVfxStyle style = HeroSwingMoves.Style(_swing.Kind);
            float duration = HeroSwingMoves.Duration(_swing);
            if (_swing.Kind == HeroSwingKind.Plunge)
            {
                // Streams behind the falling hero until the landing replaces it.
                _fx.PlayHeld(HeroSwingMoves.PlungeBase, HeroSwingMoves.PlungeTip, style, 3f, transform);
                return;
            }
            bool proceduralOnly = _swing.Kind == HeroSwingKind.PlungeLand || _swing.Kind == HeroSwingKind.SecondStepEcho;
            if (!proceduralOnly && BladeInHand())
            {
                _fx.PlayTracked(style, Mathf.Max(0f, hitTime - 0.1f), Mathf.Max(duration, _swing.ActiveTime + 0.15f));
                return;
            }
            _fx.PlayArc(HeroSwingMoves.Arc(_swing.Kind), style, hitTime, duration, transform, ArcGlowLength);
        }

        bool BladeInHand()
        {
            if (_bone == null || _visibility == null || !_visibility.IsDrawn)
                return false;
            Renderer drawn = _visibility.drawnBlade;
            if (drawn == null || !drawn.enabled || !drawn.gameObject.activeInHierarchy)
                return false;
            if (!_fitted)
                Fit(drawn);
            return true;
        }

        void FindRig()
        {
            if (_visibility != null)
                return;
            _visibility = GetComponentInChildren<KatanaVisibility>();
            if (_visibility == null)
                return;
            var animator = _visibility.GetComponent<Animator>();
            // An idle-only controller never draws the blade, so there is nothing to wait for.
            _hasSwingClips = animator != null && animator.runtimeAnimatorController != null
                && animator.runtimeAnimatorController.animationClips.Length > 1;
            _fitted = false;
            _bone = null;
            foreach (var t in _visibility.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Katana_Hand")
                {
                    _bone = t;
                    break;
                }
            }
        }

        void Fit(Renderer drawn)
        {
            _fitted = true;
            Vector3 origin = _bone.position;
            Vector3 tip = origin + _bone.rotation * FallbackTip;
            if (drawn is SkinnedMeshRenderer skinned && skinned.sharedMesh != null)
            {
                // Baking works even though the hero mesh is not CPU-readable.
                var baked = new Mesh();
                skinned.BakeMesh(baked, false);
                Vector3[] vertices = baked.vertices;
                Matrix4x4 toWorld = Matrix4x4.TRS(skinned.transform.position, skinned.transform.rotation, Vector3.one);
                float best = 0f;
                Vector3 far = tip;
                for (int i = 0; i < vertices.Length; i++)
                {
                    Vector3 p = toWorld.MultiplyPoint3x4(vertices[i]);
                    float d = (p - origin).sqrMagnitude;
                    if (d > best)
                    {
                        best = d;
                        far = p;
                    }
                }
                Destroy(baked);
                float length = Mathf.Sqrt(best);
                if (length > 0.4f && length < 1.3f)
                    tip = far;
            }
            _fx.blade = _bone;
            _fx.localBase = _bone.InverseTransformPoint(Vector3.Lerp(origin, tip, GuardFraction));
            _fx.localTip = _bone.InverseTransformPoint(tip);
        }
    }
}
