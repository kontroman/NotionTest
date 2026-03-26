using UnityEngine;

namespace NotionTestwork.Infrastructure.Configuration
{
    [CreateAssetMenu(
        fileName = "PlayerConfig",
        menuName = "Project/Configuration/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float lookSensitivity = 1.6f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float cameraHeight = 1.65f;
        [SerializeField] private float characterHeight = 1.8f;
        [SerializeField] private float characterRadius = 0.35f;
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        [SerializeField] private int toolToggleMouseButton = 0;

        public float MoveSpeed => moveSpeed;

        public float LookSensitivity => lookSensitivity;

        public float Gravity => gravity;

        public float CameraHeight => cameraHeight;

        public float CharacterHeight => characterHeight;

        public float CharacterRadius => characterRadius;

        public KeyCode InteractionKey => interactionKey;

        public int ToolToggleMouseButton => toolToggleMouseButton;

        private void OnValidate()
        {
            moveSpeed = Mathf.Max(0.1f, moveSpeed);
            lookSensitivity = Mathf.Max(0.01f, lookSensitivity);
            gravity = Mathf.Min(-0.01f, gravity);
            cameraHeight = Mathf.Max(0.5f, cameraHeight);
            characterHeight = Mathf.Max(cameraHeight, characterHeight);
            characterRadius = Mathf.Max(0.1f, characterRadius);
            toolToggleMouseButton = Mathf.Clamp(toolToggleMouseButton, 0, 6);
        }
    }
}
