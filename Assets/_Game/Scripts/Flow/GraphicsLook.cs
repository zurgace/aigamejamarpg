using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Flow
{
    /// <summary>
    /// Scales the heavier look down to the RTX 2070 floor, or up when the player asks.
    /// Floor is the default. Heavy is available and is not forced.
    /// URP Lit has no subsurface pass, and this renderer has no volumetric feature,
    /// so those two stay represented by ambient fill and fog rather than a new shader.
    /// </summary>
    public static class GraphicsLook
    {
        public enum Level
        {
            Floor = 0,
            Balanced = 1,
            Heavy = 2
        }

        const string PrefsKey = "look.level";

        public static Level Current { get; private set; } = Level.Floor;

        static Volume _volume;
        static Bloom _bloom;
        static DepthOfField _dof;
        static Material _sky;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            Current = (Level)Mathf.Clamp(PlayerPrefs.GetInt(PrefsKey, 0), 0, 2);
            Apply();
        }

        public static string Label()
        {
            return "Look: " + Current;
        }

        public static void Cycle()
        {
            Current = (Level)(((int)Current + 1) % 3);
            PlayerPrefs.SetInt(PrefsKey, (int)Current);
            PlayerPrefs.Save();
            Apply();
        }

        public static void Apply()
        {
            // Medium is the RTX 2070 play floor. High is only for the heavy look.
            QualitySettings.SetQualityLevel(Current == Level.Heavy ? 2 : 1, true);
            ApplyLight();
            ApplySkyAndFog();
            ApplyVolume();
            ApplyCamera();
        }

        static void ApplyLight()
        {
            var light = Object.FindAnyObjectByType<Light>();
            if (light == null)
                return;
            light.shadows = Current == Level.Floor ? LightShadows.Hard : LightShadows.Soft;
            light.shadowStrength = Current == Level.Heavy ? 0.85f : 0.7f;
            light.intensity = Current == Level.Heavy ? 1.15f : 1.25f;
            light.color = new Color(0.82f, 0.88f, 1f);
        }

        static void ApplySkyAndFog()
        {
            if (_sky == null)
            {
                var shader = Shader.Find("Skybox/Procedural");
                if (shader != null)
                    _sky = new Material(shader);
            }
            if (_sky != null)
            {
                _sky.SetFloat("_SunSize", 0.03f);
                _sky.SetFloat("_AtmosphereThickness", Current == Level.Heavy ? 1.15f : 0.85f);
                _sky.SetColor("_SkyTint", new Color(0.35f, 0.42f, 0.55f));
                _sky.SetColor("_GroundColor", new Color(0.12f, 0.13f, 0.16f));
                _sky.SetFloat("_Exposure", Current == Level.Heavy ? 0.85f : 0.7f);
                RenderSettings.skybox = _sky;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.28f, 0.34f, 0.46f);
            RenderSettings.ambientEquatorColor = new Color(0.18f, 0.2f, 0.24f);
            RenderSettings.ambientGroundColor = new Color(0.08f, 0.08f, 0.1f);
            RenderSettings.ambientIntensity = Current == Level.Floor ? 0.85f : 1f;
            RenderSettings.reflectionIntensity = Current == Level.Heavy ? 0.7f : 0.45f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.16f, 0.2f, 0.28f);
            RenderSettings.fogDensity = Current == Level.Floor ? 0.004f : Current == Level.Balanced ? 0.007f : 0.01f;
        }

        static void ApplyVolume()
        {
            if (_volume == null)
            {
                var go = new GameObject("LookVolume");
                Object.DontDestroyOnLoad(go);
                _volume = go.AddComponent<Volume>();
                _volume.isGlobal = true;
                _volume.priority = 10f;
                var profile = ScriptableObject.CreateInstance<VolumeProfile>();
                _volume.profile = profile;
                _bloom = profile.Add<Bloom>(true);
                _dof = profile.Add<DepthOfField>(true);
            }

            _bloom.active = Current != Level.Floor;
            _bloom.threshold.Override(1.05f);
            _bloom.intensity.Override(Current == Level.Heavy ? 0.22f : Current == Level.Balanced ? 0.12f : 0f);
            _bloom.scatter.Override(0.55f);

            // Shallow depth of field stays off on the floor and on Balanced play.
            _dof.active = Current == Level.Heavy;
            _dof.mode.Override(DepthOfFieldMode.Gaussian);
            _dof.gaussianStart.Override(18f);
            _dof.gaussianEnd.Override(42f);
            _dof.gaussianMaxRadius.Override(0.6f);
        }

        static void ApplyCamera()
        {
            var cam = Camera.main;
            if (cam == null)
                return;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = Current != Level.Floor;
            data.requiresDepthOption = CameraOverrideOption.On;
        }
    }
}
