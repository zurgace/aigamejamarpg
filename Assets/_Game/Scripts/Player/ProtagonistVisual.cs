using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Shows the imported protagonist when its Humanoid avatar is valid.
    /// Otherwise the capsule stays visible. Colliders are unchanged.
    /// </summary>
    public class ProtagonistVisual : MonoBehaviour
    {
        public Transform LeftHand { get; private set; }

        public static bool TryAttach(GameObject player)
        {
            if (player == null)
                return false;
            var existing = player.GetComponent<ProtagonistVisual>();
            if (existing != null && existing.LeftHand != null)
                return true;

            var prefab = Resources.Load<GameObject>("Protagonist");
            if (prefab == null)
                return false;

            var visual = existing != null ? existing : player.AddComponent<ProtagonistVisual>();
            var instance = Instantiate(prefab, player.transform);
            instance.name = "Protagonist";
            instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            instance.transform.localRotation = Quaternion.identity;

            var animator = instance.GetComponentInChildren<Animator>();
            if (animator == null)
                animator = instance.AddComponent<Animator>();
            var controller = Resources.Load<RuntimeAnimatorController>("Protagonist");
            if (controller != null)
                animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;

            if (animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
            {
                Destroy(instance);
                return false;
            }

            if (animator.GetComponent<KatanaVisibility>() == null)
                animator.gameObject.AddComponent<KatanaVisibility>();

            visual.LeftHand = FindBone(instance.transform, "Left_Hand") ?? FindBone(instance.transform, "LeftHand");
            var capsule = player.GetComponent<Renderer>();
            if (capsule != null)
                capsule.enabled = false;
            return visual.LeftHand != null;
        }

        static Transform FindBone(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindBone(root.GetChild(i), name);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}
