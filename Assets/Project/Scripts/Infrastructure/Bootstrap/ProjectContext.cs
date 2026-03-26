using NotionTestwork.Core;
using NotionTestwork.Gameplay.Artifacts;
using NotionTestwork.Infrastructure.Configuration;
using NotionTestwork.Infrastructure.Localization;
using NotionTestwork.Infrastructure.SceneManagement;
using NotionTestwork.Network;
using NotionTestwork.Player;
using UnityEngine;

namespace NotionTestwork.Infrastructure.Bootstrap
{
    public sealed class ProjectContext : MonoBehaviour
    {
        public static readonly string ResourcePath = "Project/Bootstrap/ProjectContext";

        private static ProjectContext instance;

        [SerializeField] private PhotonCallbacksHub photonCallbacksHub;
        [SerializeField] private SceneNavigator sceneNavigator;
        [SerializeField] private PhotonConnectionService photonConnectionService;
        [SerializeField] private PhotonRoomService photonRoomService;
        [SerializeField] private RoomStateRepository roomStateRepository;
        [SerializeField] private ArtifactCollectionService artifactCollectionService;
        [SerializeField] private LocalPlayerRegistry localPlayerRegistry;
        [SerializeField] private LocalizationService localizationService;
        [SerializeField] private SessionFlowController sessionFlowController;
        [SerializeField] private MatchFlowController matchFlowController;
        [SerializeField] private NetworkPlayerSpawner networkPlayerSpawner;

        private ProjectRuntimeSettings settings;

        public static bool HasInstance => instance != null;

        public static ProjectContext Instance => instance;

        public NetworkConfig NetworkConfig => settings.NetworkConfig;

        public GameplayConfig GameplayConfig => settings.GameplayConfig;

        public PlayerConfig PlayerConfig => settings.PlayerConfig;

        public ToolConfig ToolConfig => settings.ToolConfig;

        public GameConfig GameConfig => settings.GameConfig;

        public PhotonCallbacksHub PhotonCallbacksHub => photonCallbacksHub;

        public SceneNavigator SceneNavigator => sceneNavigator;

        public PhotonConnectionService PhotonConnectionService => photonConnectionService;

        public PhotonRoomService PhotonRoomService => photonRoomService;

        public RoomStateRepository RoomStateRepository => roomStateRepository;

        public ArtifactCollectionService ArtifactCollectionService => artifactCollectionService;

        public SessionFlowController SessionFlowController => sessionFlowController;

        public MatchFlowController MatchFlowController => matchFlowController;

        public NetworkPlayerSpawner NetworkPlayerSpawner => networkPlayerSpawner;

        public LocalPlayerRegistry LocalPlayerRegistry => localPlayerRegistry;

        public LocalizationService LocalizationService => localizationService;

        public static ProjectContext Create(ProjectRuntimeSettings runtimeSettings)
        {
            var prefab = Resources.Load<ProjectContext>(ResourcePath);

            if (prefab == null)
            {
                Debug.LogError($"ProjectContext prefab not found at Resources/{ResourcePath}.");
                return null;
            }

            var context = Instantiate(prefab);
            context.Initialize(runtimeSettings);
            instance = context;
            return context;
        }

        private void Initialize(ProjectRuntimeSettings runtimeSettings)
        {
            settings = runtimeSettings;

            if (!AreDependenciesAssigned())
            {
                Debug.LogError("ProjectContext prefab has missing component references.");
                return;
            }

            LocalizationService.Initialize();
            SceneNavigator.Initialize(NetworkConfig.MenuSceneName);
            PhotonConnectionService.Initialize(NetworkConfig, PhotonCallbacksHub);
            PhotonRoomService.Initialize(NetworkConfig, PhotonCallbacksHub);
            RoomStateRepository.Initialize(GameplayConfig, PhotonCallbacksHub);
            ArtifactCollectionService.Initialize(PhotonCallbacksHub, RoomStateRepository);
            SessionFlowController.Initialize(NetworkConfig, PhotonConnectionService, PhotonRoomService, SceneNavigator, LocalizationService);
            MatchFlowController.Initialize(GameplayConfig, RoomStateRepository, PhotonRoomService, SceneNavigator, LocalizationService);
            NetworkPlayerSpawner.Initialize(NetworkConfig, GameConfig, PhotonRoomService, LocalPlayerRegistry);
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private bool AreDependenciesAssigned()
        {
            //Не нравится, по-хорошему надо инициализацию через IPromise но тут излишне
            return photonCallbacksHub != null
                && sceneNavigator != null
                && photonConnectionService != null
                && photonRoomService != null
                && roomStateRepository != null
                && artifactCollectionService != null
                && localPlayerRegistry != null
                && localizationService != null
                && sessionFlowController != null
                && matchFlowController != null
                && networkPlayerSpawner != null;
        }
    }
}
