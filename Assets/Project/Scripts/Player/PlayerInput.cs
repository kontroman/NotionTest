using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class PlayerInput : MonoBehaviour
    {
        private PlayerConfig config;
        private bool interactionPressed;
        private bool toolTogglePressed;

        public Vector2 MoveInput { get; private set; }

        public Vector2 LookInput { get; private set; }

        public void Initialize(PlayerConfig playerConfig)
        {
            config = playerConfig;
        }

        public bool ConsumeInteractionPressed()
        {
            var wasPressed = interactionPressed;
            interactionPressed = false;
            return wasPressed;
        }

        public bool ConsumeToolTogglePressed()
        {
            var wasPressed = toolTogglePressed;
            toolTogglePressed = false;
            return wasPressed;
        }

        private void OnDisable()
        {
            MoveInput = Vector2.zero;
            LookInput = Vector2.zero;
            interactionPressed = false;
            toolTogglePressed = false;
        }

        private void Update()
        {
            MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            LookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

            interactionPressed |= Input.GetKeyDown(config.InteractionKey);
            toolTogglePressed |= Input.GetMouseButtonDown(config.ToolToggleMouseButton);
        }
    }
}
