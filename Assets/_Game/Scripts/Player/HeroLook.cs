using Game.Flow;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Placeholder hair and astral left hand on the greybox capsule.
    /// </summary>
    public class HeroLook : MonoBehaviour
    {
        public Transform LeftPalm { get; private set; }
        Renderer _hair;

        public static void Attach(GameObject player)
        {
            if (player == null)
                return;
            var look = player.GetComponent<HeroLook>();
            if (look == null)
                look = player.AddComponent<HeroLook>();
            look.Build();
            look.ApplyHair();
        }

        public static void ApplyAll()
        {
            foreach (var look in FindObjectsByType<HeroLook>())
                look.ApplyHair();
        }

        void Build()
        {
            if (_hair != null || LeftPalm != null)
                return;

            if (ProtagonistVisual.TryAttach(gameObject))
            {
                var visual = GetComponent<ProtagonistVisual>();
                var handAnchor = new GameObject("LeftPalm");
                handAnchor.transform.SetParent(visual.LeftHand, false);
                handAnchor.transform.localPosition = new Vector3(0f, 0f, 0.08f);
                LeftPalm = handAnchor.transform;
                ApplyHair();
                return;
            }

            var hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hair.name = "Hair";
            hair.transform.SetParent(transform, false);
            hair.transform.localPosition = new Vector3(0f, 0.72f, 0.02f);
            hair.transform.localScale = new Vector3(0.72f, 0.42f, 0.72f);
            Destroy(hair.GetComponent<Collider>());
            Game.Greybox.GreyboxPlay.Tint(hair, HairPalette.Current);
            _hair = hair.GetComponent<Renderer>();

            var cuff = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cuff.name = "AstralCuff";
            cuff.transform.SetParent(transform, false);
            cuff.transform.localPosition = new Vector3(-0.38f, 0.08f, 0.02f);
            cuff.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            cuff.transform.localScale = new Vector3(0.12f, 0.04f, 0.12f);
            Destroy(cuff.GetComponent<Collider>());
            Game.Greybox.GreyboxPlay.Tint(cuff, new Color(0.35f, 0.38f, 0.42f));

            var hand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hand.name = "AstralHand";
            hand.transform.SetParent(transform, false);
            hand.transform.localPosition = new Vector3(-0.42f, 0.02f, 0.22f);
            hand.transform.localScale = new Vector3(0.16f, 0.12f, 0.20f);
            Destroy(hand.GetComponent<Collider>());
            Game.Greybox.GreyboxPlay.Tint(hand, new Color(0f, 0.941f, 1f, 0.85f));
            var handRenderer = hand.GetComponent<Renderer>();
            if (handRenderer != null)
            {
                handRenderer.material.EnableKeyword("_EMISSION");
                handRenderer.material.SetColor("_EmissionColor", new Color(0f, 0.941f, 1f) * 1.6f);
            }

            var palm = new GameObject("LeftPalm");
            palm.transform.SetParent(transform, false);
            palm.transform.localPosition = new Vector3(-0.42f, 0.02f, 0.28f);
            LeftPalm = palm.transform;
        }

        public void ApplyHair()
        {
            // Hair slots are found by material name, which a hit flash hides.
            Game.Combat.HitFlash.Clear(gameObject);
            if (_hair == null && LeftPalm == null)
                Build();
            if (_hair != null)
            {
                Game.Greybox.GreyboxPlay.Tint(_hair.gameObject, HairPalette.Current);
            }
            TintHairSlot();
        }

        void TintHairSlot()
        {
            var block = new MaterialPropertyBlock();
            foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    var material = materials[i];
                    if (material == null || material.name.IndexOf("Hair_Tint", System.StringComparison.Ordinal) < 0)
                        continue;
                    renderer.GetPropertyBlock(block, i);
                    block.SetColor("_BaseColor", HairPalette.Current);
                    block.SetColor("_Color", HairPalette.Current);
                    renderer.SetPropertyBlock(block, i);
                }
            }
        }
    }
}
