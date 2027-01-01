using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Optional Iris model. The capsule stays in gameplay until QA turns this on.
    /// Boomerangs hover behind the shoulders and move to the hands only for an attack that uses them.
    /// </summary>
    public class IrisVisual : MonoBehaviour
    {
        public static bool UseModel;

        Transform _left;
        Transform _right;
        Transform _leftHand;
        Transform _rightHand;
        Transform _hoverLeft;
        Transform _hoverRight;
        Vector3 _leftHandPos;
        Quaternion _leftHandRot;
        Vector3 _rightHandPos;
        Quaternion _rightHandRot;

        public static void TryAttach(GameObject boss)
        {
            if (!UseModel || boss == null)
                return;
            var prefab = Resources.Load<GameObject>("Iris/Iris_Outfit");
            if (prefab == null)
                return;
            var visual = boss.GetComponent<IrisVisual>();
            if (visual == null)
                visual = boss.AddComponent<IrisVisual>();
            visual.Build(prefab);
        }

        public static void SetHands(GameObject boss, bool inHands)
        {
            var visual = boss != null ? boss.GetComponent<IrisVisual>() : null;
            visual?.Place(inHands);
        }

        void Build(GameObject prefab)
        {
            if (_left != null)
                return;
            var instance = Instantiate(prefab, transform);
            instance.name = "Iris_Outfit";
            instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            instance.transform.localRotation = Quaternion.identity;
            if (instance.GetComponent<Game.Characters.CorrectiveShapeDriver>() == null)
                instance.AddComponent<Game.Characters.CorrectiveShapeDriver>();
            _left = Find(instance.transform, "Boomerang_L");
            _right = Find(instance.transform, "Boomerang_R");
            _leftHand = Find(instance.transform, "Left_Hand") ?? Find(instance.transform, "LeftHand");
            _rightHand = Find(instance.transform, "Right_Hand") ?? Find(instance.transform, "RightHand");
            if (_left != null)
            {
                _leftHandPos = _left.localPosition;
                _leftHandRot = _left.localRotation;
            }
            if (_right != null)
            {
                _rightHandPos = _right.localPosition;
                _rightHandRot = _right.localRotation;
            }
            _hoverLeft = Socket(instance.transform, "BoomerangHover_L", new Vector3(-0.181f, 1.434f, -0.303f));
            _hoverRight = Socket(instance.transform, "BoomerangHover_R", new Vector3(-0.179f, 1.435f, 0.296f));
            Place(false);
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
        }

        void Place(bool inHands)
        {
            PlaceOne(_left, inHands ? _leftHand : _hoverLeft, _leftHandPos, _leftHandRot, inHands);
            PlaceOne(_right, inHands ? _rightHand : _hoverRight, _rightHandPos, _rightHandRot, inHands);
        }

        static void PlaceOne(Transform boomerang, Transform parent, Vector3 handPos, Quaternion handRot, bool inHands)
        {
            if (boomerang == null || parent == null)
                return;
            boomerang.SetParent(parent, false);
            if (inHands)
            {
                boomerang.localPosition = handPos;
                boomerang.localRotation = handRot;
            }
            else
            {
                boomerang.localPosition = Vector3.zero;
                boomerang.localRotation = Quaternion.identity;
            }
        }

        static Transform Socket(Transform root, string name, Vector3 localPosition)
        {
            var socket = new GameObject(name).transform;
            socket.SetParent(root, false);
            socket.localPosition = localPosition;
            socket.localRotation = Quaternion.identity;
            return socket;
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
