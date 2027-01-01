using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Movement Tuning", fileName = "MovementTuning")]
    public class MovementTuning : ScriptableObject
    {
        [Header("Run")]
        public float runSpeed = 8.0f;
        public float sprintSpeed = 10.5f;
        public float acceleration = 40f;
        public float deceleration = 50f;
        public float turnSpeed = 900f;

        [Header("Jump")]
        public float jumpHeight = 2.2f;
        public float timeToApex = 0.38f;
        public float gravityUp = 30.471f;
        public bool deriveRisingPhysics = true;
        public float gravityDown = 45f;
        [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;
        public float coyoteTime = 0.12f;
        public float jumpBuffer = 0.12f;

        [Header("Dash")]
        public float dashDistance = 5.0f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 0.45f;
        public float dashIFrameStart = 0.00f;
        public float dashIFrameEnd = 0.20f;
        public float actionBuffer = 0.20f;
        public float doubleJumpLaunch = 9.875f;
        public int airDashCharges = 1;

        [Header("Wall-run")]
        public float wallRunMaxTime = 1.6f;
        public float wallRunSpeed = 8.5f;
        public float wallRunDownDrift = 1.2f;
        public float wallRunDetectDistance = 0.60f;
        public float wallJumpAwaySpeed = 6.0f;
        public float wallJumpHeight = 2.2f;
        public LayerMask wallRunMask = 1 << 8;
        public string wallRunTag = "WallRunnable";
        public string wallRunTagFallback = "WallRun";

        [Header("Grounding")]
        public float groundedStickForce = 2f;
        public float fallRespawnY = -20f;
        public float fallRespawnHpFraction = 0.10f;
        public float capsuleHeight = 1.80f;
        public float capsuleRadius = 0.35f;
        public float stepOffset = 0.35f;

        public float JumpLaunchVelocity => deriveRisingPhysics
            ? 2f * jumpHeight / Mathf.Max(0.01f, timeToApex)
            : Mathf.Sqrt(2f * gravityUp * jumpHeight);

        public float RisingGravity => deriveRisingPhysics
            ? 2f * jumpHeight / Mathf.Max(0.01f, timeToApex * timeToApex)
            : gravityUp;
    }
}
