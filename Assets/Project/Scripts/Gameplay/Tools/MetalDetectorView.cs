using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Gameplay.Tools
{
    public sealed class MetalDetectorView : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] targetRenderers;

        private MaterialPropertyBlock propertyBlock;
        private ToolConfig config;
        private MetalDetectorController controller;
        private bool isInitialized;

        private void Awake()
        {
            EnsurePropertyBlock();
        }

        public void Initialize(ToolConfig toolConfig, MetalDetectorController metalDetectorController)
        {
            config = toolConfig;
            controller = metalDetectorController;
            EnsurePropertyBlock();

            controller.StateChanged += HandleStateChanged;
            isInitialized = true;
            ApplyColor(controller.IsActive ? config.ActiveColor : config.InactiveColor);
        }

        private void OnDisable()
        {
            if (!isInitialized)
                return;

            controller.StateChanged -= HandleStateChanged;
            isInitialized = false;
        }

        private void HandleStateChanged(bool isActive)
        {
            ApplyColor(isActive ? config.ActiveColor : config.InactiveColor);
        }

        private void ApplyColor(Color color)
        {
            EnsurePropertyBlock();

            if (targetRenderers == null || targetRenderers.Length == 0)
                return;

            for (var i = 0; i < targetRenderers.Length; i++)
            {
                var renderer = targetRenderers[i];

                if (renderer == null)
                    continue;

                renderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(ColorId, color);
                propertyBlock.SetColor(BaseColorId, color);
                renderer.SetPropertyBlock(propertyBlock);
            }
        }

        private void EnsurePropertyBlock()
        {
            if (propertyBlock == null)
                propertyBlock = new MaterialPropertyBlock();
        }
    }
}
