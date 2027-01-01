using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Drives the 6 pose-space corrective blendshapes exported on the retopologized
    /// Lian and Iris meshes (Outfit, PlugSuit, and Both) from Humanoid/rig joint bend angles.
    ///
    /// Blendshape names expected on each target SkinnedMeshRenderer:
    ///   - Corrective_HipFlex_L / Corrective_HipFlex_R
    ///   - Corrective_KneeBend_L / Corrective_KneeBend_R
    ///   - Corrective_ShoulderRaise_L / Corrective_ShoulderRaise_R
    ///
    /// Attach to the character root (with Animator) or assign targetRenderers manually.
    /// Runs in LateUpdate after Animator evaluation with zero per-frame allocations.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class CorrectiveShapeDriver : MonoBehaviour
    {
        [Header("Target Meshes (auto-discovered if empty)")]
        [SerializeField] private SkinnedMeshRenderer[] targetRenderers;

        [Header("Animator (optional; falls back to bone name search)")]
        [SerializeField] private Animator animator;

        [Header("Activation Angle Ranges (degrees from rest pose)")]
        [SerializeField] private float hipFlexStartDeg = 25f;
        [SerializeField] private float hipFlexFullDeg = 105f;

        [SerializeField] private float kneeBendStartDeg = 25f;
        [SerializeField] private float kneeBendFullDeg = 120f;

        [SerializeField] private float shoulderRaiseStartDeg = 30f;
        [SerializeField] private float shoulderRaiseFullDeg = 105f;

        [Range(0f, 1.5f)]
        [SerializeField] private float globalStrength = 1.0f;

        private static readonly string[] ShapeNames =
        {
            "Corrective_HipFlex_L",
            "Corrective_HipFlex_R",
            "Corrective_KneeBend_L",
            "Corrective_KneeBend_R",
            "Corrective_ShoulderRaise_L",
            "Corrective_ShoulderRaise_R",
        };

        private Transform _hipL, _hipR, _kneeL, _kneeR, _upperArmL, _upperArmR;
        private Quaternion _restHipL, _restHipR, _restKneeL, _restKneeR, _restArmL, _restArmR;
        private int[,] _shapeIndices; // [rendererIdx, 0..5]
        private bool _initialized;

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (targetRenderers == null || targetRenderers.Length == 0)
                targetRenderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);

            _hipL      = ResolveBone(HumanBodyBones.LeftUpperLeg,  "Left_UpperLeg");
            _hipR      = ResolveBone(HumanBodyBones.RightUpperLeg, "Right_UpperLeg");
            _kneeL     = ResolveBone(HumanBodyBones.LeftLowerLeg,  "Left_LowerLeg");
            _kneeR     = ResolveBone(HumanBodyBones.RightLowerLeg, "Right_LowerLeg");
            _upperArmL = ResolveBone(HumanBodyBones.LeftUpperArm,  "Left_UpperArm");
            _upperArmR = ResolveBone(HumanBodyBones.RightUpperArm, "Right_UpperArm");

            // Capture bind/rest local rotations (call while in rest pose or Awake before animation overrides)
            _restHipL  = _hipL      != null ? _hipL.localRotation      : Quaternion.identity;
            _restHipR  = _hipR      != null ? _hipR.localRotation      : Quaternion.identity;
            _restKneeL = _kneeL     != null ? _kneeL.localRotation     : Quaternion.identity;
            _restKneeR = _kneeR     != null ? _kneeR.localRotation     : Quaternion.identity;
            _restArmL  = _upperArmL != null ? _upperArmL.localRotation : Quaternion.identity;
            _restArmR  = _upperArmR != null ? _upperArmR.localRotation : Quaternion.identity;

            _shapeIndices = new int[targetRenderers.Length, ShapeNames.Length];
            for (int r = 0; r < targetRenderers.Length; r++)
            {
                var smr = targetRenderers[r];
                var mesh = smr != null ? smr.sharedMesh : null;
                for (int s = 0; s < ShapeNames.Length; s++)
                {
                    _shapeIndices[r, s] = mesh != null ? mesh.GetBlendShapeIndex(ShapeNames[s]) : -1;
                }
            }

            _initialized = true;
        }

        private Transform ResolveBone(HumanBodyBones humanBone, string fallbackName)
        {
            if (animator != null && animator.isHuman)
            {
                Transform t = animator.GetBoneTransform(humanBone);
                if (t != null) return t;
            }
            return FindDeepChild(transform, fallbackName);
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            if (parent.name == name) return parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                var found = FindDeepChild(parent.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        private void LateUpdate()
        {
            if (!_initialized) Initialize();

            float wHipL  = EvalWeight(_hipL,      _restHipL,  hipFlexStartDeg,       hipFlexFullDeg);
            float wHipR  = EvalWeight(_hipR,      _restHipR,  hipFlexStartDeg,       hipFlexFullDeg);
            float wKneeL = EvalWeight(_kneeL,     _restKneeL, kneeBendStartDeg,      kneeBendFullDeg);
            float wKneeR = EvalWeight(_kneeR,     _restKneeR, kneeBendStartDeg,      kneeBendFullDeg);
            float wArmL  = EvalWeight(_upperArmL, _restArmL,  shoulderRaiseStartDeg, shoulderRaiseFullDeg);
            float wArmR  = EvalWeight(_upperArmR, _restArmR,  shoulderRaiseStartDeg, shoulderRaiseFullDeg);

            for (int r = 0; r < targetRenderers.Length; r++)
            {
                var smr = targetRenderers[r];
                if (smr == null || !smr.gameObject.activeInHierarchy) continue;

                SetShape(smr, _shapeIndices[r, 0], wHipL);
                SetShape(smr, _shapeIndices[r, 1], wHipR);
                SetShape(smr, _shapeIndices[r, 2], wKneeL);
                SetShape(smr, _shapeIndices[r, 3], wKneeR);
                SetShape(smr, _shapeIndices[r, 4], wArmL);
                SetShape(smr, _shapeIndices[r, 5], wArmR);
            }
        }

        private float EvalWeight(Transform bone, Quaternion restRot, float startDeg, float fullDeg)
        {
            if (bone == null) return 0f;
            float deg = Quaternion.Angle(restRot, bone.localRotation);
            float t = Mathf.InverseLerp(startDeg, fullDeg, deg);
            // Smoothstep for natural anatomical ramp-in
            t = t * t * (3f - 2f * t);
            return Mathf.Clamp(t * globalStrength * 100f, 0f, 150f);
        }

        private static void SetShape(SkinnedMeshRenderer smr, int idx, float weight0To100)
        {
            if (idx >= 0) smr.SetBlendShapeWeight(idx, weight0To100);
        }
    }
}
