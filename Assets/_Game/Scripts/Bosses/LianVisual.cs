using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Optional Lian model. The capsule stays in gameplay until QA turns this on.
    /// The glaive is reparented to Right_Hand at runtime.
    /// </summary>
    public class LianVisual : MonoBehaviour
    {
        public static bool UseModel;

        public static void TryAttach(GameObject boss)
        {
            if (!UseModel || boss == null)
                return;
            var prefab = Resources.Load<GameObject>("Lian/Lian_Outfit");
            if (prefab == null)
                return;
            var instance = Instantiate(prefab, boss.transform);
            instance.name = "Lian_Outfit";
            instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            instance.transform.localRotation = Quaternion.identity;
            if (instance.GetComponent<Game.Characters.CorrectiveShapeDriver>() == null)
                instance.AddComponent<Game.Characters.CorrectiveShapeDriver>();
            AttachGlaive(instance.transform);
            var renderer = boss.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
            var gear = boss.transform.Find("SignatureGear");
            if (gear != null)
                gear.gameObject.SetActive(false);
        }

        static void AttachGlaive(Transform root)
        {
            Transform glaive = Find(root, "Glaive");
            Transform hand = Find(root, "Right_Hand") ?? Find(root, "RightHand");
            if (glaive == null || hand == null)
                return;
            glaive.SetParent(hand, true);
        }

        static Transform Find(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = Find(root.GetChild(i), name);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}
