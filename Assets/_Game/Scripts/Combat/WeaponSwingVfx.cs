using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Combat
{
    /// <summary>
    /// Laser glow, swoosh trail and wind warp for any swung weapon.
    /// Put it on a weapon and set the blade ends. It can follow the blade
    /// (BeginSwing/EndSwing, or automatically by speed) or play a procedural arc.
    /// Draws without adding child objects and never touches the weapon's mesh or material.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public class WeaponSwingVfx : MonoBehaviour
    {
        const string GlowPath = "VFX/WeaponSwingGlow";
        const string WarpPath = "VFX/WeaponSwingWarp";

        [Tooltip("Transform the blade ends are measured from. Defaults to this transform.")]
        public Transform blade;
        [Tooltip("Optional anchors. When both are set they replace the local offsets.")]
        public Transform baseAnchor;
        public Transform tipAnchor;
        public Vector3 localBase = Vector3.zero;
        public Vector3 localTip = new Vector3(0f, 0f, 1f);
        public SwingVfxStyle style = SwingVfxStyle.Light;

        [Header("Automatic swings")]
        [Tooltip("Start and stop the effect from how fast the tip moves.")]
        public bool autoDetect;
        public float autoStartSpeed = 6f;
        public float autoStopSpeed = 3f;
        [Tooltip("Body the weapon belongs to. Its own movement is ignored when measuring speed.")]
        public Transform owner;

        [Tooltip("Bend the background around the swing. Wind strands show either way.")]
        public bool distortBackground = true;

        static Material _glowMaterial;
        static Material _warpMaterial;
        static bool _loaded;

        readonly SwingVfxGeometry _fx = new SwingVfxGeometry();
        SwingArcPlayer _arc;
        Mesh _glowMesh;
        Mesh _warpMesh;
        Transform _arcOwner;
        Vector3 _arcOwnerPosition;
        bool _followOwner;
        bool _tracking;
        float _trackDelay;
        float _trackCharge;
        Transform _heldBy;
        Vector3 _heldBase;
        Vector3 _heldTip;
        float _trackLeft;
        bool _trackTimed;
        bool _charging;
        SwingVfxStyle _trackStyle;
        Vector3 _lastLocalTip;
        bool _hasLastTip;
        bool _holdsWarp;

        public bool IsSwinging => _tracking || (_arc != null && _arc.IsPlaying);
        public bool IsVisible => _fx.IsVisible;

        Transform Blade => blade != null ? blade : transform;
        Vector3 BasePoint => _heldBy != null ? _heldBy.TransformPoint(_heldBase)
            : baseAnchor != null && tipAnchor != null ? baseAnchor.position : Blade.TransformPoint(localBase);
        Vector3 TipPoint => _heldBy != null ? _heldBy.TransformPoint(_heldTip)
            : baseAnchor != null && tipAnchor != null ? tipAnchor.position : Blade.TransformPoint(localTip);

        /// <summary>Adds the effect to a weapon and fits the blade ends to its mesh.</summary>
        public static WeaponSwingVfx Attach(GameObject weapon, SwingVfxStyle swingStyle)
        {
            var fx = weapon.GetComponent<WeaponSwingVfx>();
            if (fx == null)
                fx = weapon.AddComponent<WeaponSwingVfx>();
            fx.style = swingStyle;
            fx.FitToMesh();
            return fx;
        }

        /// <summary>Uses the longest axis of the weapon mesh. The end farther from the pivot is the tip.</summary>
        public bool FitToMesh()
        {
            var filter = GetComponentInChildren<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
                return false;
            Bounds bounds = filter.sharedMesh.bounds;
            Vector3 size = bounds.size;
            Vector3 axis = size.x >= size.y && size.x >= size.z ? Vector3.right : size.y >= size.z ? Vector3.up : Vector3.forward;
            Vector3 half = Vector3.Scale(axis, bounds.extents);
            Vector3 a = filter.transform.TransformPoint(bounds.center - half);
            Vector3 b = filter.transform.TransformPoint(bounds.center + half);
            if ((a - transform.position).sqrMagnitude > (b - transform.position).sqrMagnitude)
                (a, b) = (b, a);
            blade = filter.transform;
            localBase = blade.InverseTransformPoint(Vector3.Lerp(a, b, 0.25f));
            localTip = blade.InverseTransformPoint(b);
            return true;
        }

        /// <summary>Follows the blade until EndSwing. Also usable as an animation event.</summary>
        public void BeginSwing()
        {
            BeginSwing(style);
        }

        void BeginSwing(SwingVfxStyle swingStyle)
        {
            StopArc();
            _trackStyle = swingStyle;
            _tracking = true;
            _trackTimed = false;
            _charging = false;
            _followOwner = false;
            _fx.GlowLength = 0f;
            _fx.Begin(BasePoint, TipPoint, swingStyle);
        }

        /// <summary>
        /// Holds a blade pose fixed to <paramref name="space"/> and leaves a trail in the world
        /// as that space moves, for plunges and dashes. Ends after <paramref name="duration"/>.
        /// </summary>
        public void PlayHeld(Vector3 basePoint, Vector3 tipPoint, SwingVfxStyle swingStyle, float duration, Transform space)
        {
            Stop();
            _heldBy = space != null ? space : transform;
            _heldBase = basePoint;
            _heldTip = tipPoint;
            _trackStyle = swingStyle;
            _trackLeft = duration;
            _trackTimed = true;
            _tracking = true;
            _followOwner = false;
            _fx.GlowLength = 0f;
            _fx.Begin(BasePoint, TipPoint, swingStyle);
        }

        /// <summary>Charges during <paramref name="delay"/>, then follows the blade for <paramref name="duration"/>.</summary>
        public void PlayTracked(SwingVfxStyle swingStyle, float delay, float duration)
        {
            Stop();
            _trackStyle = swingStyle;
            _trackDelay = delay;
            _trackCharge = Mathf.Max(delay, 0.01f);
            _fx.GlowLength = 0f;
            _trackLeft = duration;
            _trackTimed = true;
            _charging = true;
            _followOwner = false;
        }

        public void EndSwing()
        {
            if (_tracking || _charging)
                _fx.End();
            _tracking = false;
            _charging = false;
            _trackTimed = false;
            _heldBy = null;
        }

        /// <summary>Plays a procedural swing in <paramref name="space"/>'s frame.</summary>
        public void PlayArc(SwingArc arc, SwingVfxStyle swingStyle, float hitTime, float duration, Transform space, float glowLength = 0f)
        {
            EndSwing();
            if (_arc == null)
                _arc = new SwingArcPlayer(_fx);
            _arcOwner = space != null ? space : transform;
            FollowOwner();
            _arcOwnerPosition = _arcOwner.position;
            _followOwner = true;
            _fx.GlowLength = glowLength;
            _arc.Play(arc, swingStyle, hitTime, duration);
        }

        /// <summary>Stops emitting. Trails already drawn fade out.</summary>
        public void Stop()
        {
            StopArc();
            EndSwing();
        }

        public void ClearImmediate()
        {
            Stop();
            _fx.Clear();
            ReleaseWarp();
        }

        void StopArc()
        {
            _arc?.Stop();
        }

        void FollowOwner()
        {
            if (!_followOwner || _arcOwner == null)
                return;
            Vector3 now = _arcOwner.position;
            Vector3 delta = now - _arcOwnerPosition;
            _arcOwnerPosition = now;
            if (delta.sqrMagnitude > 16f)
                _fx.Clear();
            else if (delta.sqrMagnitude > 0f)
                _fx.Translate(delta);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            FollowOwner();
            if (dt > 0f)
            {
                _fx.Tick(dt);
                if (autoDetect)
                    Detect(dt);
                if (_trackTimed)
                    AdvanceTimed(dt);
                else if (_tracking)
                    _fx.PushSmooth(BasePoint, TipPoint, dt);
                if (_arc != null && _arc.IsPlaying)
                {
                    if (_arcOwner == null)
                        _arc.Stop();
                    else
                        _arc.Advance(dt, _arcOwner.position, _arcOwner.rotation);
                }
            }
            Draw();
        }

        void AdvanceTimed(float dt)
        {
            if (_charging)
            {
                _trackDelay -= dt;
                if (_trackDelay > 0f)
                {
                    _fx.Charge(BasePoint, TipPoint, _trackStyle, 1f - _trackDelay / _trackCharge);
                    return;
                }
                _charging = false;
                _tracking = true;
                _fx.Begin(BasePoint, TipPoint, _trackStyle);
                return;
            }
            _fx.PushSmooth(BasePoint, TipPoint, dt);
            _trackLeft -= dt;
            if (_trackLeft <= 0f)
                EndSwing();
        }

        void Detect(float dt)
        {
            Vector3 tip = TipPoint;
            Vector3 local = owner != null ? owner.InverseTransformPoint(tip) : tip;
            if (_hasLastTip && !_trackTimed)
            {
                Vector3 moved = local - _lastLocalTip;
                if (owner != null)
                    moved = owner.TransformVector(moved);
                float speed = moved.magnitude / dt;
                if (!_tracking && speed >= autoStartSpeed)
                    BeginSwing(style);
                else if (_tracking && speed < autoStopSpeed)
                    EndSwing();
            }
            _lastLocalTip = local;
            _hasLastTip = true;
        }

        void Draw()
        {
            if (!_fx.IsVisible)
            {
                ReleaseWarp();
                return;
            }
            Camera cam = Camera.main;
            if (cam == null || !LoadMaterials())
                return;

            bool warp = distortBackground && _warpMaterial != null && HoldWarp(cam);
            if (!warp)
                ReleaseWarp();
            _fx.Detail = Game.Flow.GraphicsLook.Current == Game.Flow.GraphicsLook.Level.Floor ? 1 : 2;
            _fx.Build(cam.transform.position, warp);

            if (warp && _fx.Warp.Indices.Count > 0)
            {
                Upload(ref _warpMesh, _fx.Warp, false);
                Graphics.DrawMesh(_warpMesh, Matrix4x4.identity, _warpMaterial, gameObject.layer, null, 0, null, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
            }
            if (_fx.Glow.Indices.Count > 0)
            {
                Upload(ref _glowMesh, _fx.Glow, QualitySettings.activeColorSpace == ColorSpace.Linear);
                Graphics.DrawMesh(_glowMesh, Matrix4x4.identity, _glowMaterial, gameObject.layer, null, 0, null, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
            }
        }

        static bool LoadMaterials()
        {
            if (!_loaded)
            {
                _loaded = true;
                _glowMaterial = Usable(Resources.Load<Material>(GlowPath));
                _warpMaterial = Usable(Resources.Load<Material>(WarpPath));
                if (_glowMaterial == null)
                    Debug.LogWarning("WeaponSwingVfx: missing or unsupported material Resources/" + GlowPath);
            }
            return _glowMaterial != null;
        }

        static Material Usable(Material material)
        {
            return material != null && material.shader != null && material.shader.isSupported ? material : null;
        }

        static void Upload(ref Mesh mesh, SwingVfxBuffer buffer, bool toLinear)
        {
            if (mesh == null)
            {
                mesh = new Mesh { name = "WeaponSwingVfx", hideFlags = HideFlags.HideAndDontSave };
                mesh.MarkDynamic();
            }
            if (toLinear)
            {
                // Vertex colours skip the sRGB conversion that material colours get.
                for (int i = 0; i < buffer.Colors.Count; i++)
                {
                    Color c = buffer.Colors[i];
                    Color linear = c.linear;
                    linear.a = c.a;
                    buffer.Colors[i] = linear;
                    Vector4 e = buffer.Extra[i];
                    Color s = new Color(e.x, e.y, e.z).linear;
                    buffer.Extra[i] = new Vector4(s.r, s.g, s.b, e.w);
                }
            }
            mesh.Clear();
            mesh.SetVertices(buffer.Positions);
            mesh.SetColors(buffer.Colors);
            mesh.SetUVs(0, buffer.Uvs);
            mesh.SetUVs(1, buffer.Extra);
            mesh.SetTriangles(buffer.Indices, 0, true);
        }

        // The Medium pipeline leaves the opaque texture off. Turn it on for the
        // camera only while some swing needs it, then put the old setting back.
        static Camera _warpCamera;
        static CameraOverrideOption _savedOption;
        static int _warpUsers;

        bool HoldWarp(Camera cam)
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
                return false;
            if (_warpCamera != cam)
            {
                if (_warpUsers > 0 && _warpCamera != null)
                    _warpCamera.GetUniversalAdditionalCameraData().requiresColorOption = _savedOption;
                var data = cam.GetUniversalAdditionalCameraData();
                _savedOption = data.requiresColorOption;
                data.requiresColorOption = CameraOverrideOption.On;
                _warpCamera = cam;
            }
            if (!_holdsWarp)
            {
                _holdsWarp = true;
                _warpUsers++;
            }
            return true;
        }

        void ReleaseWarp()
        {
            if (!_holdsWarp)
                return;
            _holdsWarp = false;
            _warpUsers--;
            if (_warpUsers > 0)
                return;
            _warpUsers = 0;
            if (_warpCamera != null)
                _warpCamera.GetUniversalAdditionalCameraData().requiresColorOption = _savedOption;
            _warpCamera = null;
        }

        void OnDisable()
        {
            ClearImmediate();
            _hasLastTip = false;
        }

        void OnDestroy()
        {
            ReleaseWarp();
            if (_glowMesh != null)
                Destroy(_glowMesh);
            if (_warpMesh != null)
                Destroy(_warpMesh);
        }
    }
}
