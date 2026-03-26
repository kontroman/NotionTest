using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovementController : MonoBehaviour
    {
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform lookPivot;

        private PlayerConfig config;
        private PlayerInput playerInput;
        private float verticalVelocity;
        private float lookPitch;

        public float LookPitch => lookPitch;

        public Transform LookPivot => lookPivot;

        public void Initialize(PlayerConfig playerConfig, PlayerInput input)
        {
            config = playerConfig;
            playerInput = input;
            ConfigureCharacterController();
            lookPivot.localPosition = new Vector3(0f, config.CameraHeight, 0f);
        }

        public void ApplyRemotePitch(float pitch)
        {
            lookPitch = Mathf.Clamp(pitch, -85f, 85f);
            lookPivot.localRotation = Quaternion.Euler(lookPitch, 0f, 0f);
        }

        private void Update()
        {
            UpdateLook();
            UpdateMovement();
        }

        private void UpdateLook()
        {
            transform.Rotate(Vector3.up * (playerInput.LookInput.x * config.LookSensitivity));
            lookPitch = Mathf.Clamp(lookPitch - (playerInput.LookInput.y * config.LookSensitivity), -85f, 85f);
            lookPivot.localRotation = Quaternion.Euler(lookPitch, 0f, 0f);
        }

        private void UpdateMovement()
        {
            var moveInput = playerInput.MoveInput;
            var move = transform.forward * moveInput.y + transform.right * moveInput.x;

            if (move.sqrMagnitude > 1f)
                move.Normalize();

            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += config.Gravity * Time.deltaTime;
            var velocity = move * config.MoveSpeed;
            velocity.y = verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }

        private void ConfigureCharacterController()
        {
            characterController.height = config.CharacterHeight;
            characterController.radius = config.CharacterRadius;
            characterController.center = new Vector3(0f, config.CharacterHeight * 0.5f, 0f);
        }
    }
}
