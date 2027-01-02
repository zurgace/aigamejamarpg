using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Swaps a body's materials for flat white for a moment, then puts the originals back.
    /// Telegraph markers keep their own colour.
    /// </summary>
    public class HitFlash : MonoBehaviour
    {
        public const string ShaderResource = "HitFeel/HitFlash";

        struct Swapped
        {
            public Renderer Renderer;
            public Material[] Original;
        }

        static Material _white;
        readonly List<Swapped> _swapped = new List<Swapped>();
        readonly List<Renderer> _renderers = new List<Renderer>();
        float _remaining;
        int _startFrame;

        public static void Begin(GameObject body, float seconds)
        {
            if (body == null || seconds <= 0f || !body.activeInHierarchy || WhiteMaterial() == null)
                return;
            var flash = body.GetComponent<HitFlash>();
            if (flash == null)
                flash = body.AddComponent<HitFlash>();
            flash.Show(seconds);
        }

        public static void Clear(GameObject body)
        {
            var flash = body != null ? body.GetComponent<HitFlash>() : null;
            if (flash != null)
                flash.Restore();
        }

        public static bool IsTelegraphPart(string objectName)
        {
            return objectName == "ShardlineEdge"
                || objectName.IndexOf("Telegraph", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>Only solid surfaces flash. Transparent glow and effect meshes keep their look.</summary>
        public static bool CanFlash(int renderQueue)
        {
            return renderQueue <= (int)UnityEngine.Rendering.RenderQueue.GeometryLast;
        }

        static Material WhiteMaterial()
        {
            if (_white != null)
                return _white;
            var shader = Resources.Load<Shader>(ShaderResource);
            if (shader != null && shader.isSupported)
                _white = new Material(shader) { name = "HitFlashWhite" };
            return _white;
        }

        void Show(float seconds)
        {
            if (_swapped.Count == 0)
            {
                _startFrame = Time.frameCount;
                GetComponentsInChildren(_renderers);
                for (int i = 0; i < _renderers.Count; i++)
                    Swap(_renderers[i]);
                _renderers.Clear();
            }
            _remaining = Mathf.Max(_remaining, seconds);
        }

        void Swap(Renderer target)
        {
            if (!(target is MeshRenderer) && !(target is SkinnedMeshRenderer))
                return;
            if (IsTelegraphPart(target.name))
                return;

            // Disabled renderers are swapped too, so a blade drawn mid-flash matches the body.
            var original = target.sharedMaterials;
            var white = new Material[original.Length];
            bool any = false;
            for (int i = 0; i < original.Length; i++)
            {
                var material = original[i];
                bool swap = material != null && CanFlash(material.renderQueue);
                white[i] = swap ? _white : material;
                any |= swap;
            }
            if (!any)
                return;
            target.sharedMaterials = white;
            _swapped.Add(new Swapped { Renderer = target, Original = original });
        }

        void Update()
        {
            if (_remaining <= 0f || Time.frameCount == _startFrame)
                return;
            _remaining -= HitFeedback.DeltaTime;
            if (_remaining <= 0f)
                Restore();
        }

        void OnDisable()
        {
            Restore();
        }

        void Restore()
        {
            _remaining = 0f;
            for (int i = 0; i < _swapped.Count; i++)
            {
                var entry = _swapped[i];
                if (entry.Renderer == null)
                    continue;
                var current = entry.Renderer.sharedMaterials;
                if (current.Length != entry.Original.Length)
                    continue;
                // A slot that other code replaced during the flash keeps its new material.
                for (int slot = 0; slot < current.Length; slot++)
                {
                    if (current[slot] == _white)
                        current[slot] = entry.Original[slot];
                }
                entry.Renderer.sharedMaterials = current;
            }
            _swapped.Clear();
        }
    }
}
