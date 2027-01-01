using Game.Flow;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Placeholder hair and left-arm salvage gauntlet on the greybox capsule.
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
            if (_hair != null)
                return;

            var hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hair.name = "Hair";
            hair.transform.SetParent(transform, false);
            hair.transform.localPosition = new Vector3(0f, 0.72f, 0.02f);
            hair.transform.localScale = new Vector3(0.72f, 0.42f, 0.72f);
            Destroy(hair.GetComponent<Collider>());
            Game.Greybox.GreyboxPlay.Tint(hair, HairPalette.Current);
            _hair = hair.GetComponent<Renderer>();

            var gauntlet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gauntlet.name = "SalvageGauntlet";
            gauntlet.transform.SetParent(transform, false);
            gauntlet.transform.localPosition = new Vector3(-0.42f, 0.05f, 0.12f);
            gauntlet.transform.localScale = new Vector3(0.16f, 0.28f, 0.22f);
            Destroy(gauntlet.GetComponent<Collider>());
            Game.Greybox.GreyboxPlay.Tint(gauntlet, new Color(0.42f, 0.45f, 0.48f));

            var palm = new GameObject("LeftPalm");
            palm.transform.SetParent(transform, false);
            palm.transform.localPosition = new Vector3(-0.42f, 0.02f, 0.28f);
            LeftPalm = palm.transform;
        }

        public void ApplyHair()
        {
            if (_hair == null)
                Build();
            if (_hair != null)
            {
                Game.Greybox.GreyboxPlay.Tint(_hair.gameObject, HairPalette.Current);
            }
        }
    }
}
