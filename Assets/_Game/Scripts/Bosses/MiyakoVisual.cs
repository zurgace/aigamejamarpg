using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Optional Miyako model. The capsule stays in gameplay until QA turns this on.
    /// The staff sits on Right_Hand, and the lantern housing stays a detachable child.
    /// </summary>
    public class MiyakoVisual : MonoBehaviour
    {
        public static bool UseModel;

        public static void TryAttach(GameObject boss)
        {
            if (!UseModel || boss == null)
                return;
            var catalog = Resources.Load<Game.Data.MiyakoModelCatalog>("MiyakoModels");
            var outfit = catalog != null ? catalog.outfit : null;
            var staffPrefab = catalog != null ? catalog.staff : null;
            if (outfit == null || staffPrefab == null)
                return;
            var instance = Instantiate(outfit, boss.transform);
            instance.name = "Miyako_Outfit";
            instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            instance.transform.localRotation = Quaternion.identity;
            AttachStaff(instance.transform, staffPrefab);
            var renderer = boss.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
            var gear = boss.transform.Find("SignatureGear");
            if (gear != null)
                gear.gameObject.SetActive(false);
        }

        static void AttachStaff(Transform root, GameObject staffPrefab)
        {
            Transform hand = Find(root, "Right_Hand") ?? Find(root, "RightHand");
            if (hand == null)
                return;
            var staff = Instantiate(staffPrefab, hand);
            staff.name = "Miyako_Staff";
            staff.transform.localPosition = Vector3.zero;
            staff.transform.localRotation = Quaternion.identity;
            Transform housing = Find(staff.transform, "miyako_staff_housing_detachable");
            if (housing != null)
                housing.SetParent(staff.transform, true);
        }

        public static Transform FindHousing(Transform boss)
        {
            return boss == null ? null : Find(boss, "miyako_staff_housing_detachable");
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
