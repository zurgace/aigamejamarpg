using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Flow
{
    /// <summary>
    /// Dresses playable scenes as a rustic synthwave wasteland.
    /// Floors stay cracked concrete with no cyan grid. Neon is dull, and some
    /// edge lights are dead or broken. Wear, rust, and unrepaired damage stay visible.
    /// Floor, Balanced, and Heavy still scale the existing GraphicsLook options.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public class WastelandLook : MonoBehaviour
    {
        const string RootName = "WastelandLook";

        static readonly Color Concrete = new Color(0.34f, 0.30f, 0.26f);
        static readonly Color Ruin = new Color(0.18f, 0.16f, 0.15f);
        static readonly Color Rust = new Color(0.40f, 0.18f, 0.08f);
        static readonly Color Dead = new Color(0.08f, 0.08f, 0.09f);
        static readonly Color DullCyan = new Color(0.16f, 0.38f, 0.42f);
        static readonly Color DullPink = new Color(0.38f, 0.16f, 0.28f);
        // Sky-tinted distance fog. Kept lighter than the old near-black fade so telegraphs stay readable.
        public static readonly Color DistanceFog = new Color(0.26f, 0.30f, 0.36f);

        static WastelandLook _instance;
        static Material _concreteMat;
        static Material _ruinMat;
        static Material _rustMat;
        static Material _deadMat;
        static Material _cyanMat;
        static Material _pinkMat;
        static Material _sunMat;

        string _dressedScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            Ensure();
        }

        public static void Ensure()
        {
            if (_instance != null)
                return;
            var go = new GameObject(RootName);
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<WastelandLook>();
        }

        public static void RefreshAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = DistanceFog;
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void Start()
        {
            StartCoroutine(DressAfterBuild());
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _dressedScene = null;
            StartCoroutine(DressAfterBuild());
        }

        IEnumerator DressAfterBuild()
        {
            yield return null;
            yield return null;
            Dress(SceneManager.GetActiveScene().name);
        }

        void Dress(string sceneName)
        {
            if (_dressedScene == sceneName)
                return;
            if (!IsWorldScene(sceneName))
                return;

            _dressedScene = sceneName;
            EnsureMaterials();
            RefreshAtmosphere();
            RecolorWorld();
            ClearOldDressing();

            var root = new GameObject("WastelandDressing");
            int towers = GraphicsLook.Current == GraphicsLook.Level.Floor ? 14 : GraphicsLook.Current == GraphicsLook.Level.Balanced ? 22 : 30;
            int debris = GraphicsLook.Current == GraphicsLook.Level.Floor ? 18 : GraphicsLook.Current == GraphicsLook.Level.Balanced ? 28 : 40;
            int edges = GraphicsLook.Current == GraphicsLook.Level.Floor ? 16 : GraphicsLook.Current == GraphicsLook.Level.Balanced ? 24 : 32;

            PlaceSkyline(root.transform, towers);
            PlaceDebris(root.transform, debris);
            PlaceEdgesAndWear(root.transform, edges);
            PlaceSun(root.transform);
        }

        static bool IsWorldScene(string sceneName)
        {
            return sceneName == GameFlow.Sector1Scene
                || sceneName == GameFlow.Sector2Scene
                || sceneName == GameFlow.Sector3Scene
                || sceneName == GameFlow.Sector3ArenaScene
                || sceneName == GameFlow.BossScene
                || sceneName == GameFlow.TutorialScene
                || sceneName == GameFlow.HomeBaseScene
                || sceneName == GameFlow.FinalScene
                || sceneName == "Greybox_Arena";
        }

        static void ClearOldDressing()
        {
            var old = GameObject.Find("WastelandDressing");
            if (old != null)
                Destroy(old);
        }

        static void RecolorWorld()
        {
            var renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (var renderer in renderers)
            {
                if (renderer == null || ShouldSkip(renderer.gameObject))
                    continue;

                var bounds = renderer.bounds;
                bool floor = bounds.size.y <= 1.4f && (bounds.size.x >= 1.6f || bounds.size.z >= 1.6f);
                bool wall = bounds.size.y >= 1.6f && (bounds.size.x <= 1.2f || bounds.size.z <= 1.2f || bounds.size.y > bounds.size.x);
                if (!floor && !wall)
                    continue;

                var color = ReadColor(renderer);
                if (IsReserved(color))
                    continue;

                renderer.sharedMaterial = floor ? _concreteMat : _ruinMat;
                renderer.material.color = floor ? Concrete : Ruin;
                if (floor && renderer.material.HasProperty("_BaseMap") && _concreteMat.HasProperty("_BaseMap"))
                {
                    renderer.material.SetTexture("_BaseMap", _concreteMat.GetTexture("_BaseMap"));
                    renderer.material.SetTextureScale("_BaseMap", FloorScale(bounds.center));
                    renderer.material.SetTextureOffset("_BaseMap", FloorOffset(bounds.center));
                }
                if (floor && renderer.material.HasProperty("_BumpMap") && _concreteMat.HasProperty("_BumpMap"))
                {
                    renderer.material.SetTexture("_BumpMap", _concreteMat.GetTexture("_BumpMap"));
                    renderer.material.SetTextureScale("_BumpMap", FloorScale(bounds.center));
                    renderer.material.SetTextureOffset("_BumpMap", FloorOffset(bounds.center));
                    renderer.material.EnableKeyword("_NORMALMAP");
                }
            }
        }

        static bool ShouldSkip(GameObject go)
        {
            if (go == null)
                return true;
            if (go.CompareTag("Player"))
                return true;
            string n = go.name;
            return n.Contains("Player")
                || n.Contains("Robot")
                || n.Contains("Dummy")
                || n.Contains("Boss")
                || n.Contains("Lian")
                || n.Contains("Iris")
                || n.Contains("Miyako")
                || n.Contains("Hero")
                || n.Contains("Telegraph")
                || n.Contains("HUD")
                || n.Contains("Wasteland");
        }

        static Color ReadColor(Renderer renderer)
        {
            var mat = renderer.sharedMaterial;
            if (mat == null)
                return Color.gray;
            if (mat.HasProperty("_BaseColor"))
                return mat.GetColor("_BaseColor");
            if (mat.HasProperty("_Color"))
                return mat.GetColor("_Color");
            return mat.color;
        }

        static Vector2 FloorScale(Vector3 center)
        {
            // Break the 4x tile without changing the concrete colour or adding rust.
            float scale = 3.5f + Mathf.Abs(Mathf.Sin(center.x * 0.17f + center.z * 0.11f)) * 1.2f;
            return new Vector2(scale, scale * 0.94f);
        }

        static Vector2 FloorOffset(Vector3 center)
        {
            return new Vector2(Mathf.Repeat(center.x * 0.07f, 1f), Mathf.Repeat(center.z * 0.05f, 1f));
        }

        static bool IsReserved(Color color)
        {
            // Keep checkpoint purple, cache gold, and attack telegraphs readable.
            bool purple = color.b > 0.55f && color.r > 0.35f && color.g < 0.5f;
            bool gold = color.r > 0.8f && color.g > 0.6f && color.b < 0.45f;
            bool telegraphRed = color.r > 0.7f && color.g < 0.35f && color.b < 0.3f;
            bool telegraphWhite = color.r > 0.9f && color.g > 0.9f && color.b > 0.9f;
            return purple || gold || telegraphRed || telegraphWhite;
        }

        static void PlaceSkyline(Transform root, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float side = (i % 2 == 0) ? -1f : 1f;
                float x = side * (28f + (i % 5) * 7f);
                float z = -20f + i * 18f;
                float h = 22f + (i % 6) * 6f;
                float w = 7f + (i % 3) * 2f;
                var tower = MakeBox(root, "WastelandTower_" + i, new Vector3(x, 2.2f - 8f, z), new Vector3(w * 1.15f, 4.4f, w), _ruinMat, Ruin);
                tower.transform.rotation = Quaternion.Euler((i % 4) * 1.5f, i * 17f, (i % 3) * 1.2f);
                MakeLocalBox(tower.transform, "Shaft", new Vector3(0f, 0.85f, 0f), new Vector3(0.78f, h / 4.4f * 0.62f, 0.78f), _ruinMat, Ruin);
                MakeLocalBox(tower.transform, "Setback", new Vector3(-0.04f, 0.85f + h / 4.4f * 0.38f, 0.02f), new Vector3(0.58f, h / 4.4f * 0.22f, 0.56f), _ruinMat, Ruin);
                MakeLocalBox(tower.transform, "Crown", new Vector3(0.06f, 0.85f + h / 4.4f * 0.52f, -0.03f), new Vector3(0.38f, 0.08f, 0.36f), _deadMat, Dead).transform.localRotation = Quaternion.Euler(8f, 12f, 6f);
                MakeLocalBox(tower.transform, "Collapse", new Vector3(0.42f, 0.35f, 0.28f), new Vector3(0.28f, 0.22f, 0.26f), _deadMat, Dead).transform.localRotation = Quaternion.Euler(16f, 18f, 20f);
                MakeLocalBox(tower.transform, "Wear", new Vector3(0.4f, 0.2f, 0.52f), new Vector3(0.08f, 0.18f, 0.04f), _rustMat, Rust);
                bool live = i % 3 != 0;
                MakeLocalBox(tower.transform, live ? "LightLive" : "LightDead", new Vector3(0f, 0.55f, 0.52f), new Vector3(0.4f, 0.015f, 0.02f), live ? (i % 2 == 0 ? _cyanMat : _pinkMat) : _deadMat, live ? (i % 2 == 0 ? DullCyan : DullPink) : Dead);
                MakeLocalBox(tower.transform, "LightDeadGap", new Vector3(0.28f, 0.55f, 0.52f), new Vector3(0.16f, 0.015f, 0.02f), _deadMat, Dead);
            }
        }

        static void PlaceDebris(Transform root, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = ((i * 13) % 46) - 23f;
                if (Mathf.Abs(x) < 8f)
                    x += x < 0f ? -10f : 10f;
                float y = 4f + (i % 7) * 1.7f;
                float z = -10f + i * 16f;
                var slab = MakeBox(root, "WastelandDebris_" + i, new Vector3(x, y, z), new Vector3(3.2f + (i % 3), 0.45f, 2.1f + (i % 2)), _concreteMat, Concrete);
                slab.transform.rotation = Quaternion.Euler(8f + i * 3f, i * 21f, 6f);
                MakeLocalBox(slab.transform, "Rust", new Vector3(0.2f, 0.55f, 0f), new Vector3(0.35f, 0.12f, 0.35f), _rustMat, Rust);
                if (i % 2 == 0)
                    MakeLocalBox(slab.transform, "DeadEdge", new Vector3(0f, 0.2f, 0.52f), new Vector3(0.7f, 0.12f, 0.04f), _deadMat, Dead);
            }
        }

        static void PlaceEdgesAndWear(Transform root, int count)
        {
            var floors = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            int placed = 0;
            foreach (var renderer in floors)
            {
                if (placed >= count)
                    break;
                if (renderer == null || ShouldSkip(renderer.gameObject))
                    continue;
                var bounds = renderer.bounds;
                if (bounds.size.y > 1.4f || (bounds.size.x < 3f && bounds.size.z < 3f))
                    continue;
                if (IsReserved(ReadColor(renderer)))
                    continue;

                float y = bounds.max.y + 0.06f;
                bool live = placed % 3 != 1;
                bool broken = placed % 4 == 0;
                var mat = !live ? _deadMat : (placed % 2 == 0 ? _cyanMat : _pinkMat);
                var color = !live ? Dead : (placed % 2 == 0 ? DullCyan : DullPink);
                float length = Mathf.Max(bounds.size.x, bounds.size.z) * (broken ? 0.45f : 0.9f);
                var edge = MakeBox(root, "WastelandEdge_" + placed, new Vector3(bounds.center.x, y, bounds.max.z - 0.08f), new Vector3(length, 0.08f, 0.08f), mat, color);
                if (broken)
                    edge.transform.rotation = Quaternion.Euler(0f, 12f, 18f);
                MakeBox(root, "WastelandRust_" + placed, new Vector3(bounds.min.x + 0.4f, y, bounds.center.z), new Vector3(0.7f, 0.05f, 1.1f), _rustMat, Rust);
                if (placed % 2 == 0)
                    MakeBox(root, "WastelandRubble_" + placed, new Vector3(bounds.max.x - 0.6f, bounds.max.y + 0.2f, bounds.center.z), new Vector3(0.9f, 0.35f, 0.7f), _concreteMat, Concrete);
                placed++;
            }
        }

        static void PlaceSun(Transform root)
        {
            var sun = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            sun.name = "WastelandRetroSun";
            sun.transform.SetParent(root, false);
            sun.transform.position = new Vector3(18f, 28f, 220f);
            sun.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            sun.transform.localScale = new Vector3(36f, 0.2f, 36f);
            var col = sun.GetComponent<Collider>();
            if (col != null)
                Destroy(col);
            var renderer = sun.GetComponent<Renderer>();
            renderer.sharedMaterial = _sunMat;
            renderer.material.color = new Color(0.72f, 0.32f, 0.38f);
        }

        static GameObject MakeLocalBox(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material, Color color)
        {
            var go = MakeBox(parent, name, parent.position, localScale, material, color);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            return go;
        }

        static GameObject MakeBox(Transform parent, string name, Vector3 position, Vector3 scale, Material material, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = position;
            go.transform.localScale = scale;
            var col = go.GetComponent<Collider>();
            if (col != null)
                Destroy(col);
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.material.color = color;
            return go;
        }

        static void EnsureMaterials()
        {
            if (_concreteMat != null)
                return;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            _concreteMat = MakeMat(shader, Concrete, null, 0f);
            _ruinMat = MakeMat(shader, Ruin, null, 0f);
            _rustMat = MakeMat(shader, Rust, null, 0f);
            _deadMat = MakeMat(shader, Dead, null, 0f);
            _cyanMat = MakeMat(shader, DullCyan, DullCyan, 0.28f);
            _pinkMat = MakeMat(shader, DullPink, DullPink, 0.24f);
            _sunMat = MakeMat(shader, new Color(0.72f, 0.32f, 0.38f), new Color(0.72f, 0.32f, 0.38f), 0.9f);

            var albedo = Resources.Load<Texture>("Wasteland/T_Wasteland_Concrete_Albedo");
            var normal = Resources.Load<Texture>("Wasteland/T_Wasteland_Concrete_Normal");
            if (albedo != null && _concreteMat.HasProperty("_BaseMap"))
            {
                _concreteMat.SetTexture("_BaseMap", albedo);
                _concreteMat.SetTextureScale("_BaseMap", new Vector2(4f, 4f));
            }
            if (normal != null && _concreteMat.HasProperty("_BumpMap"))
            {
                _concreteMat.SetTexture("_BumpMap", normal);
                _concreteMat.SetTextureScale("_BumpMap", new Vector2(4f, 4f));
                _concreteMat.EnableKeyword("_NORMALMAP");
            }
        }

        static Material MakeMat(Shader shader, Color color, Color? emit, float emitStrength)
        {
            var mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.12f);
            if (emit.HasValue && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emit.Value * emitStrength);
            }
            return mat;
        }
    }
}
