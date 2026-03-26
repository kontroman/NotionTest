using UnityEngine;

namespace NotionTestwork.Infrastructure.Configuration
{
    [CreateAssetMenu(
        fileName = "ProjectRuntimeSettings",
        menuName = "Project/Configuration/Runtime Settings")]
    public sealed class ProjectRuntimeSettings : ScriptableObject
    {
        public static readonly string ResourcePath = "Project/Configuration/ProjectRuntimeSettings";

        [SerializeField] private NetworkConfig networkConfig;
        [SerializeField] private GameplayConfig gameplayConfig;
        [SerializeField] private PlayerConfig playerConfig;
        [SerializeField] private ToolConfig toolConfig;
        [SerializeField] private GameConfig gameConfig = new();

        public NetworkConfig NetworkConfig => networkConfig;

        public GameplayConfig GameplayConfig => gameplayConfig;

        public PlayerConfig PlayerConfig => playerConfig;

        public ToolConfig ToolConfig => toolConfig;

        public GameConfig GameConfig => gameConfig;

        public bool IsValid()
        {
            return networkConfig != null
                && gameplayConfig != null
                && playerConfig != null
                && toolConfig != null
                && gameConfig != null;
        }

        private void OnValidate()
        {
            gameConfig ??= new GameConfig();
            gameConfig.Validate();
        }
    }
}
