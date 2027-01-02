using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Flow
{
    /// <summary>
    /// Scales the approved look. Floor stays on the RTX 2070 Medium pipeline.
    /// Heavy turns on the heavier URP effects. Fog is atmospheric perspective only.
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
        static ScreenSpaceAmbientOcclusionVolumeOverride _ao;
        static SurfaceCacheGIVolumeOverride _gi;
        static Material _sky;
        static Material _contact;
        static Material _rays;
        static Texture _hdri;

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
            // Medium is the RTX 2070 floor. High is only for the heavy look.
            QualitySettings.SetQualityLevel(Current == Level.Heavy ? 2 : 1, true);
            ApplyLight();
            ApplySky();
            ApplyAtmosphere();
            ApplyVolume();
            ApplyFeatures();
            ApplyCamera();
            WastelandLook.RefreshAtmosphere();
            DynamicGI.UpdateEnvironment();
        }

        static void ApplyLight()
        {
            var key = FindKeyLight();
            if (key == null)
                return;

            // One directional key. Extra suns flatten the wasteland and fight the sky.
            var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var light in lights)
            {
                if (light != null && light.type == LightType.Directional && light != key)
                    light.enabled = false;
            }

            key.enabled = true;
            key.shadows = Current == Level.Floor ? LightShadows.Hard : LightShadows.Soft;
            key.shadowStrength = Current == Level.Heavy ? 0.9f : 0.72f;
            // Warm key, same exposure as the placeholder. Cool shade comes from the night sky.
            key.intensity = 1.25f;
            key.color = new Color(0.96f, 0.90f, 0.82f);
            key.transform.rotation = Quaternion.Euler(28f, -35f, 0f);
        }

        static Light FindKeyLight()
        {
            Light fallback = null;
            var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var light in lights)
            {
                if (light == null || light.type != LightType.Directional)
                    continue;
                if (light.enabled)
                    return light;
                if (fallback == null)
                    fallback = light;
            }
            return fallback;
        }

        static void ApplySky()
        {
            if (_hdri == null)
                _hdri = Resources.Load<Texture>("Look/NightHdri");
            if (_sky == null)
            {
                var skyAsset = Resources.Load<Material>("Look/NightSky");
                if (skyAsset != null)
                    _sky = new Material(skyAsset);
                if (_sky != null && _hdri != null)
                {
                    _sky.SetTexture("_MainTex", _hdri);
                    _sky.SetFloat("_Mapping", 1f);
                    _sky.SetFloat("_ImageType", 0f);
                    _sky.SetFloat("_MirrorOnBack", 0f);
                }
            }
            if (_sky != null)
            {
                // Floor stays readable. The night sky is the only sky, and it should still read behind combat.
                _sky.SetFloat("_Exposure", Current == Level.Heavy ? 1.05f : Current == Level.Balanced ? 1f : 0.95f);
                _sky.SetFloat("_Rotation", 140f);
                RenderSettings.skybox = _sky;
            }

            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = Current == Level.Floor ? 0.8f : 1f;
            RenderSettings.reflectionIntensity = Current == Level.Heavy ? 0.85f : 0.5f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }

        static void ApplyAtmosphere()
        {
            // Atmospheric perspective only. Volumetric rays are a separate pass.
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            // Sky-tinted distance fade. Darker than this crushed the far floor and the telegraphs.
            RenderSettings.fogColor = WastelandLook.DistanceFog;
            RenderSettings.fogDensity = Current == Level.Floor ? 0.0035f : Current == Level.Balanced ? 0.006f : 0.0085f;
        }

        static void ApplyVolume()
        {
            if (_volume == null)
            {
                var go = new GameObject("LookVolume");
                Object.DontDestroyOnLoad(go);
                _volume = go.AddComponent<Volume>();
                _volume.isGlobal = true;
                _volume.priority = 20f;
                var profile = ScriptableObject.CreateInstance<VolumeProfile>();
                _volume.profile = profile;
                _bloom = profile.Add<Bloom>(true);
                _dof = profile.Add<DepthOfField>(true);
                _ao = profile.Add<ScreenSpaceAmbientOcclusionVolumeOverride>(true);
                _gi = profile.Add<SurfaceCacheGIVolumeOverride>(true);
            }

            _bloom.active = Current != Level.Floor;
            _bloom.threshold.Override(1.05f);
            _bloom.intensity.Override(Current == Level.Heavy ? 0.2f : Current == Level.Balanced ? 0.1f : 0f);
            _bloom.scatter.Override(0.55f);

            _dof.active = Current == Level.Heavy;
            _dof.mode.Override(DepthOfFieldMode.Gaussian);
            _dof.gaussianStart.Override(18f);
            _dof.gaussianEnd.Override(42f);
            _dof.gaussianMaxRadius.Override(0.55f);

            // GTAO is the URP ambient occlusion mode. Its contact darkening is separate
            // from the contact-shadow pass.
            _ao.active = true;
            _ao.mode = Current == Level.Floor ? ScreenSpaceAmbientOcclusionMode.SSAO : ScreenSpaceAmbientOcclusionMode.GTAO;
            _ao.quality = Current == Level.Heavy ? ScreenSpaceAmbientOcclusionQuality.High : ScreenSpaceAmbientOcclusionQuality.Low;
            _ao.intensity = Current == Level.Floor ? 0.25f : Current == Level.Balanced ? 0.4f : 0.55f;
            _ao.radius = Current == Level.Heavy ? 0.35f : 0.25f;

            bool heavyGi = Current == Level.Heavy;
            _gi.active = heavyGi;
            _gi.enabled.Override(heavyGi);
            _gi.intensity.Override(heavyGi ? 1f : 0f);
        }

        static void ApplyFeatures()
        {
            EnsureMaterials();
            var contact = FindFeature<ContactShadowFeature>();
            var rays = FindFeature<VolumetricRayFeature>();
            var key = FindKeyLight();
            if (contact != null)
            {
                contact.SetActive(Current != Level.Floor);
                contact.material = _contact;
                if (_contact != null)
                {
                    _contact.SetVector("_ContactParams", new Vector4(Current == Level.Heavy ? 0.45f : 0.28f, Current == Level.Heavy ? 12f : 6f, 0.12f, Current == Level.Heavy ? 0.55f : 0.35f));
                    Vector3 dir = key != null ? -key.transform.forward : Vector3.up;
                    _contact.SetVector("_ContactLightDir", dir);
                }
            }
            if (rays != null)
            {
                rays.SetActive(Current != Level.Floor);
                rays.material = _rays;
                if (_rays != null)
                {
                    _rays.SetVector("_RayParams", new Vector4(Current == Level.Heavy ? 24f : 10f, Current == Level.Heavy ? 0.045f : 0.025f, Current == Level.Heavy ? 0.55f : 0.3f, 48f));
                    Vector3 dir = key != null ? -key.transform.forward : Vector3.up;
                    _rays.SetVector("_RayLightDir", dir);
                    _rays.SetVector("_RayLightColor", key != null ? (Vector4)key.color : Vector4.one);
                }
            }

            var gi = FindFeatureByName("SurfaceCacheGI");
            if (gi != null)
                gi.SetActive(Current == Level.Heavy);
        }

        static void ApplyCamera()
        {
            var cam = Camera.main;
            if (cam == null)
                return;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.requiresDepthOption = CameraOverrideOption.On;
        }

        static void EnsureMaterials()
        {
            if (_contact == null)
            {
                var contactAsset = Resources.Load<Material>("Look/ContactShadows");
                if (contactAsset != null)
                    _contact = new Material(contactAsset);
            }
            if (_rays == null)
            {
                var rayAsset = Resources.Load<Material>("Look/VolumetricRays");
                if (rayAsset != null)
                    _rays = new Material(rayAsset);
            }
        }

        static T FindFeature<T>() where T : ScriptableRendererFeature
        {
            foreach (var feature in AllFeatures())
            {
                if (feature is T match)
                    return match;
            }
            return null;
        }

        static ScriptableRendererFeature FindFeatureByName(string token)
        {
            foreach (var feature in AllFeatures())
            {
                if (feature != null && feature.GetType().Name.Contains(token))
                    return feature;
            }
            return null;
        }

        static System.Collections.Generic.List<ScriptableRendererFeature> AllFeatures()
        {
            var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline == null)
                return new System.Collections.Generic.List<ScriptableRendererFeature>();
            var list = pipeline.rendererDataList;
            if (list.Length == 0 || list[0] == null)
                return new System.Collections.Generic.List<ScriptableRendererFeature>();
            return list[0].rendererFeatures;
        }
    }
}
