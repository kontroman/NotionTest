using UnityEngine;

namespace NotionTestwork.Infrastructure.Configuration
{
    [CreateAssetMenu(
        fileName = "ToolConfig",
        menuName = "Project/Configuration/Tool Config")]
    public sealed class ToolConfig : ScriptableObject
    {
        [SerializeField] private Color inactiveColor = new(0.35f, 0.35f, 0.35f);
        [SerializeField] private Color activeColor = new(0.1f, 0.9f, 0.45f);
        [SerializeField] private bool toggleMode = true;
        [SerializeField] private float cooldown = 0f;

        public Color InactiveColor => inactiveColor;

        public Color ActiveColor => activeColor;

        public bool ToggleMode => toggleMode;

        public float Cooldown => cooldown;

        private void OnValidate()
        {
            cooldown = Mathf.Max(0f, cooldown);
        }
    }
}
