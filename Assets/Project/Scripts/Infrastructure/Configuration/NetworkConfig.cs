using UnityEngine;

namespace NotionTestwork.Infrastructure.Configuration
{
    [CreateAssetMenu(
        fileName = "NetworkConfig",
        menuName = "Project/Configuration/Network Config")]
    public sealed class NetworkConfig : ScriptableObject
    {
        [SerializeField] private string gameVersion = "0.1.0";
        [SerializeField] private byte roomMaxPlayers = 8;
        [SerializeField] private string roomNamePrefix = "room";
        [SerializeField] private bool automaticallySyncScene = true;
        [SerializeField] private bool reconnectAndRejoin = false;
        [SerializeField] private string menuSceneName = "Menu";
        [SerializeField] private string gameSceneName = "Game";
        [SerializeField] private string playerPrefabResourcePath = "Project/Prefabs/NetworkPlayer";
        [SerializeField] private int serializationRate = 20;
        [SerializeField] private int sendRate = 30;

        public string GameVersion => gameVersion;

        public byte RoomMaxPlayers => roomMaxPlayers;

        public string RoomNamePrefix => roomNamePrefix;

        public bool AutomaticallySyncScene => automaticallySyncScene;

        public bool ReconnectAndRejoin => reconnectAndRejoin;

        public string MenuSceneName => menuSceneName;

        public string GameSceneName => gameSceneName;

        public string PlayerPrefabResourcePath => playerPrefabResourcePath;

        public int SerializationRate => serializationRate;

        public int SendRate => sendRate;

        private void OnValidate()
        {
            roomMaxPlayers = (byte)Mathf.Clamp(roomMaxPlayers, 1, 20);
            serializationRate = Mathf.Clamp(serializationRate, 1, 60);
            sendRate = Mathf.Clamp(sendRate, 1, 60);
            roomNamePrefix = string.IsNullOrWhiteSpace(roomNamePrefix) ? "room" : roomNamePrefix.Trim();
            menuSceneName = string.IsNullOrWhiteSpace(menuSceneName) ? "Menu" : menuSceneName.Trim();
            gameSceneName = string.IsNullOrWhiteSpace(gameSceneName) ? "Game" : gameSceneName.Trim();
            playerPrefabResourcePath = string.IsNullOrWhiteSpace(playerPrefabResourcePath)
                ? "Project/Prefabs/NetworkPlayer"
                : playerPrefabResourcePath.Trim();
            gameVersion = string.IsNullOrWhiteSpace(gameVersion) ? "0.1.0" : gameVersion.Trim();
        }
    }
}
