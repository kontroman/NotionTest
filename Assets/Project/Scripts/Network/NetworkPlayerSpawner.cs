using System;
using System.Collections;
using Photon.Pun;
using NotionTestwork.Infrastructure.Configuration;
using NotionTestwork.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NotionTestwork.Network
{
    public sealed class NetworkPlayerSpawner : MonoBehaviour
    {
        private NetworkConfig config;
        private GameConfig gameConfig;
        private PhotonRoomService roomService;
        private LocalPlayerRegistry localPlayerRegistry;
        private WaitForSeconds spawnRetryDelay;
        private bool hasSpawnedPlayer;
        private Coroutine spawnRoutine;

        public void Initialize(
            NetworkConfig networkConfig,
            GameConfig runtimeGameConfig,
            PhotonRoomService photonRoomService,
            LocalPlayerRegistry registry)
        {
            config = networkConfig;
            gameConfig = runtimeGameConfig;
            roomService = photonRoomService;
            localPlayerRegistry = registry;
            spawnRetryDelay = new WaitForSeconds(gameConfig.SpawnRetryInterval);

            SceneManager.sceneLoaded += HandleSceneLoaded;
            roomService.JoinedRoom += HandleJoinedRoom;
            roomService.LeftRoom += HandleLeftRoom;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            roomService.JoinedRoom -= HandleJoinedRoom;
            roomService.LeftRoom -= HandleLeftRoom;
        }

        private void HandleSceneLoaded(Scene _, LoadSceneMode __)
        {
            TryStartSpawnRoutine();
        }

        private void HandleJoinedRoom()
        {
            TryStartSpawnRoutine();
        }

        private void HandleLeftRoom()
        {
            ResetSpawnState();
        }

        private void TryStartSpawnRoutine()
        {
            if (!IsGameSceneActive() || !PhotonNetwork.InRoom || hasSpawnedPlayer)
                return;

            if (HasLocalPlayerInScene())
            {
                hasSpawnedPlayer = true;
                return;
            }

            if (spawnRoutine != null)
                return;

            spawnRoutine = StartCoroutine(SpawnWhenReady());
        }

        //по-хорошему потом избавиться от корутин надо будет
        private IEnumerator SpawnWhenReady()
        {
            var timeoutAt = Time.realtimeSinceStartup + gameConfig.SpawnRetryTimeout;

            while (Time.realtimeSinceStartup < timeoutAt)
            {
                if (!PhotonNetwork.InRoom || hasSpawnedPlayer)
                    break;

                if (!IsGameSceneActive())
                    break;

                if (HasLocalPlayerInScene())
                {
                    hasSpawnedPlayer = true;
                    break;
                }

                if (PlayerSpawnPoint.Count > 0)
                {
                    var spawnIndex = Mathf.Abs(PhotonNetwork.LocalPlayer.ActorNumber - 1) % PlayerSpawnPoint.Count;
                    var selectedSpawnPoint = PlayerSpawnPoint.GetPoint(spawnIndex);

                    try
                    {
                        var playerObject = PhotonNetwork.Instantiate(
                            config.PlayerPrefabResourcePath,
                            selectedSpawnPoint.Position,
                            selectedSpawnPoint.Rotation);

                        if (playerObject != null)
                        {
                            hasSpawnedPlayer = true;
                            break;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                yield return spawnRetryDelay;
            }

            spawnRoutine = null;
        }

        private void ResetSpawnState()
        {
            hasSpawnedPlayer = false;

            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
        }

        private bool HasLocalPlayerInScene()
        {
            if (localPlayerRegistry.LocalPlayer != null)
                return true;

            return PhotonNetwork.LocalPlayer != null && PhotonNetwork.LocalPlayer.TagObject is PlayerRoot;
        }

        private bool IsGameSceneActive()
        {
            return SceneManager.GetActiveScene().name == config.GameSceneName;
        }
    }
}
