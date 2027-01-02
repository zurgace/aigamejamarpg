using Game.Combat;
using Game.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Enemies
{
    /// <summary>Shared materials and collider-free shapes for enemy weapons and telegraphs.</summary>
    public static class EnemyProps
    {
        public static readonly Color Red = new Color(0.878f, 0.251f, 0.184f); // #E0402F

        static RobotModelCatalog _catalog;
        static Material _lines, _white, _red;
        static Mesh _cube, _diamond, _triangle;

        static RobotModelCatalog Catalog
        {
            get
            {
                if (_catalog == null)
                    _catalog = Resources.Load<RobotModelCatalog>("RobotModels");
                return _catalog;
            }
        }

        public static Color TelegraphColor(TelegraphKind kind) => kind == TelegraphKind.RedUnparryable ? Red : Color.white;

        public static Material Body(Color color)
        {
            var source = Catalog != null ? Catalog.propMaterial : null;
            var material = Instance(source);
            if (material != null)
                SetBase(material, color);
            return material;
        }

        public static Material Glow(Color color)
        {
            var source = Catalog != null ? Catalog.glowMaterial : null;
            var material = Instance(source);
            if (material != null)
            {
                material.EnableKeyword("_EMISSION");
                SetGlow(material, color, 1f);
            }
            return material;
        }

        public static Material WhiteGlow()
        {
            if (_white == null)
                _white = Glow(Color.white);
            return _white;
        }

        public static Material RedGlow()
        {
            if (_red == null)
                _red = Glow(Red);
            return _red;
        }

        public static Material Cloak()
        {
            var source = Catalog != null ? Catalog.cloakMaterial : null;
            return source != null ? new Material(source) : null;
        }

        static Material Instance(Material source)
        {
            if (source != null)
                return new Material(source);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");
            return shader != null ? new Material(shader) : null;
        }

        public static void SetBase(Material material, Color color)
        {
            if (material == null)
                return;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            else
                material.color = color;
        }

        public static void SetGlow(Material material, Color color, float strength)
        {
            if (material == null)
                return;
            Color c = color * strength;
            c.a = 1f;
            if (material.HasProperty("_EmissionColor"))
            {
                SetBase(material, Color.black);
                material.SetColor("_EmissionColor", c);
            }
            else
            {
                SetBase(material, c);
            }
        }

        public static GameObject Shape(string name, Transform parent, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = parent.gameObject.layer;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            if (material != null)
                renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        public static LineRenderer Line(string name, Transform parent)
        {
            if (_lines == null)
            {
                var shader = Shader.Find("Sprites/Default");
                if (shader != null)
                    _lines = new Material(shader);
            }
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.loop = true;
            line.numCornerVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            if (_lines != null)
                line.sharedMaterial = _lines;
            line.enabled = false;
            return line;
        }

        public static Mesh Cube
        {
            get
            {
                if (_cube == null)
                {
                    var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    _cube = temp.GetComponent<MeshFilter>().sharedMesh;
                    temp.SetActive(false);
                    if (Application.isPlaying)
                        Object.Destroy(temp);
                    else
                        Object.DestroyImmediate(temp);
                }
                return _cube;
            }
        }

        /// <summary>Upright diamond, 1 m tall, for parryable attacks.</summary>
        public static Mesh Diamond
        {
            get
            {
                if (_diamond == null)
                    _diamond = Bipyramid(4, 0.3f);
                return _diamond;
            }
        }

        /// <summary>Upright triangle, 1 m tall, for attacks that must be dodged.</summary>
        public static Mesh Triangle
        {
            get
            {
                if (_triangle == null)
                    _triangle = Pyramid(3, 0.42f);
                return _triangle;
            }
        }

        static Vector3 Rim(int i, int sides, float radius, float y)
        {
            float a = i * Mathf.PI * 2f / sides;
            return new Vector3(Mathf.Sin(a) * radius, y, Mathf.Cos(a) * radius);
        }

        static Mesh Bipyramid(int sides, float radius)
        {
            var v = new Vector3[sides * 6];
            for (int i = 0; i < sides; i++)
            {
                Vector3 a = Rim(i, sides, radius, 0f), b = Rim(i + 1, sides, radius, 0f);
                v[i * 6] = Vector3.up * 0.5f; v[i * 6 + 1] = a; v[i * 6 + 2] = b;
                v[i * 6 + 3] = Vector3.down * 0.5f; v[i * 6 + 4] = b; v[i * 6 + 5] = a;
            }
            return Flat(v);
        }

        static Mesh Pyramid(int sides, float radius)
        {
            var v = new Vector3[sides * 3 + 3];
            for (int i = 0; i < sides; i++)
            {
                v[i * 3] = Vector3.up * 0.5f; v[i * 3 + 1] = Rim(i, sides, radius, -0.4f); v[i * 3 + 2] = Rim(i + 1, sides, radius, -0.4f);
            }
            v[sides * 3] = Rim(0, sides, radius, -0.4f);
            v[sides * 3 + 1] = Rim(2, sides, radius, -0.4f);
            v[sides * 3 + 2] = Rim(1, sides, radius, -0.4f);
            return Flat(v);
        }

        static Mesh Flat(Vector3[] vertices)
        {
            var triangles = new int[vertices.Length];
            for (int i = 0; i < triangles.Length; i++)
                triangles[i] = i;
            var mesh = new Mesh { vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
