using NotionTestwork.Gameplay.Tools;
using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class PlayerToolController : MonoBehaviour
    {
        private ToolConfig toolConfig;
        private PlayerInput playerInput;
        private MetalDetectorController metalDetectorController;
        private float nextToggleTime;

        public void Initialize(ToolConfig config, PlayerInput input, MetalDetectorController controller)
        {
            toolConfig = config;
            playerInput = input;
            metalDetectorController = controller;
        }

        private void Update()
        {
            if (toolConfig.ToggleMode)
            {
                if (!playerInput.ConsumeToolTogglePressed() || Time.time < nextToggleTime)
                    return;

                metalDetectorController.Toggle();
                nextToggleTime = Time.time + toolConfig.Cooldown;

                return;
            }

            metalDetectorController.SetActive(Input.GetMouseButton(0));
        }
    }
}
