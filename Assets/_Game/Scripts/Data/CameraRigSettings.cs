using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Exploration camera values. Defaults match the proposed camera spec.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Camera Rig Settings", fileName = "CameraRigSettings")]
    public class CameraRigSettings : ScriptableObject
    {
        [Header("Legacy fallback")]
        public float legacyDistance = 4.5f;
        public float legacyPivotHeight = 1.4f;
        public float legacyPitch = 12f;
        public float legacyMinPitch = -25f;
        public float legacyMaxPitch = 55f;
        public Vector3 legacyShoulder = new Vector3(0.4f, 0.2f, 0f);
        public float legacyVerticalArm = 0.4f;
        public Vector3 legacyDamping = new Vector3(0.1f, 0.15f, 0.2f);
        public float legacyFov = 60f;

        [Header("Exploration base")]
        public float distance = 3.3f;
        public float pivotHeight = 1.35f;
        public float fov = 60f;
        public float shoulder = 0.45f;
        public float pitch = 8f;
        public float verticalArm = 0.2f;
        public float minPitch = -15f;
        public float maxPitch = 55f;

        [Header("Damping")]
        public float dampLateral = 0.08f;
        public float dampForward = 0.12f;
        public float dampVertical = 0.18f;
        public float snapDistance = 6f;

        [Header("Idle")]
        public float idleDelay = 3f;
        public float idleDistance = 2.8f;
        public float idlePivotHeight = 1.3f;
        public float idleFov = 55f;
        public float idleShoulder = 0.5f;
        public float idleBlendIn = 1.5f;
        public float idleBlendOut = 0.3f;
        public float idleSpeed = 0.2f;

        [Header("Sprint")]
        public float sprintDistance = 4.1f;
        public float sprintPivotHeight = 1.4f;
        public float sprintFov = 67f;
        public float sprintShoulder = 0.4f;
        public float sprintSpeed = 8.5f;
        public float sprintBlendIn = 0.4f;
        public float sprintBlendOut = 0.5f;

        [Header("Parkour")]
        public float wallRunDistance = 4f;
        public float wallRunFov = 68f;
        public float wallRunShoulder = 0.6f;
        public float wallJumpDistance = 4.3f;
        public float wallJumpFov = 70f;
        public float doubleJumpDistance = 3.9f;
        public float doubleJumpFov = 65f;
        public float diveDistance = 5f;
        public float divePivotHeight = 1.2f;
        public float diveFov = 72f;
        public float diveShoulder = 0.25f;
        public float divePitch = 25f;
        public float dashDistanceAdd = 0.4f;
        public float dashFovAdd = 4f;
        public float dashFovMax = 74f;

        [Header("Corridor")]
        public float corridorDelay = 1.5f;
        public float corridorRamp = 0.75f;
        public float corridorYawCap = 30f;
        public float corridorDeadzone = 5f;
        public float corridorPitchRate = 10f;
        public float corridorMinSpeed = 2f;
        public float lookMouseDeadzone = 0.01f;
        public float lookStickDeadzone = 0.15f;

        [Header("Collision")]
        public float collisionRadius = 0.25f;
        public float collisionSkin = 0.1f;
        public float collisionReturnDelay = 0.1f;
        public float collisionReturnTime = 0.35f;
        public float minDistance = 1f;

        public static CameraRigSettings Load()
        {
            var loaded = Resources.Load<CameraRigSettings>("CameraRigSettings");
            return loaded != null ? loaded : CreateInstance<CameraRigSettings>();
        }
    }
}
