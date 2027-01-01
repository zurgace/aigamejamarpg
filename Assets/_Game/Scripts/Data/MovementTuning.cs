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
        public float turnSpeed = 720f;

        [Header("Jump")]
        public float jumpHeight = 2.2f;
        public float timeToApex = 0.38f;
        public float gravityUp = 30f;
        public float gravityDown = 45f;
        [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;
        public float coyoteTime = 0.12f;
        public float jumpBuffer = 0.12f;

        [Header("Dash")]
        public float dashDistance = 5.0f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 0.45f;
        public float dashIFrameStart = 0.05f;
        public float dashIFrameEnd = 0.22f;
        public int airDashCharges = 1;

        [Header("Wall-run")]
        public float wallRunMaxTime = 1.6f;
        public float wallRunSpeed = 8.5f;
        public float wallRunDownDrift = 1.2f;
        public float wallRunDetectDistance = 0.7f;
        public float wallJumpAwaySpeed = 6.0f;
        public float wallJumpHeight = 2.0f;
        public LayerMask wallRunMask = ~0;

        [Header("Grounding")]
        public float groundedStickForce = 4f;
        public float fallRespawnY = -20f;
    }
}
