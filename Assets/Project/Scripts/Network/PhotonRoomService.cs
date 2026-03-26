using System;
using Photon.Pun;
using Photon.Realtime;
using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Network
{
    public sealed class PhotonRoomService : MonoBehaviour
    {
        private NetworkConfig config;
        private PhotonCallbacksHub callbacksHub;

        public event Action JoinStarted;
        public event Action JoinedRoom;
        public event Action LeftRoom;
        public event Action<string> JoinFailed;
        public event Action LeavingRoom;

        public bool IsJoining { get; private set; }
        public bool IsLeaving { get; private set; }

        public void Initialize(NetworkConfig networkConfig, PhotonCallbacksHub hub)
        {
            config = networkConfig;
            callbacksHub = hub;

            callbacksHub.JoinedRoom += HandleJoinedRoom;
            callbacksHub.LeftRoom += HandleLeftRoom;
            callbacksHub.JoinRandomFailed += HandleJoinRandomFailed;
            callbacksHub.CreateRoomFailed += HandleCreateRoomFailed;
            callbacksHub.Disconnected += _ => ResetFlags();
        }

        public bool JoinRandomOrCreateRoom()
        {
            if (IsJoining || IsLeaving || PhotonNetwork.InRoom)
                return false;

            if (!PhotonNetwork.IsConnectedAndReady)
            {
                JoinFailed?.Invoke("No connection to Photon Master server.");
                return false;
            }

            IsJoining = true;
            JoinStarted?.Invoke();

            if (!PhotonNetwork.JoinRandomRoom())
            {
                IsJoining = false;
                JoinFailed?.Invoke("Failed to start JoinRandomRoom.");
                return false;
            }

            return true;
        }

        public bool LeaveRoom()
        {
            if (IsLeaving)
                return false;

            if (!PhotonNetwork.InRoom)
            {
                LeftRoom?.Invoke();
                return false;
            }

            IsLeaving = true;
            LeavingRoom?.Invoke();

            if (!PhotonNetwork.LeaveRoom())
            {
                IsLeaving = false;
                JoinFailed?.Invoke("Failed to start leaving the room.");
                return false;
            }

            return true;
        }

        private void HandleJoinRandomFailed(short returnCode, string message)
        {
            var roomName = $"{config.RoomNamePrefix}_{Guid.NewGuid():N}".Substring(0, config.RoomNamePrefix.Length + 9);
            var roomOptions = new RoomOptions
            {
                MaxPlayers = config.RoomMaxPlayers,
                CleanupCacheOnLeave = true,
                EmptyRoomTtl = 0,
            };

            if (!PhotonNetwork.CreateRoom(roomName, roomOptions, TypedLobby.Default))
            {
                IsJoining = false;
                JoinFailed?.Invoke(
                    $"Failed to join a random room ({returnCode}): {message}");
            }
        }

        private void HandleCreateRoomFailed(short returnCode, string message)
        {
            IsJoining = false;
            JoinFailed?.Invoke(
                $"Failed to create room ({returnCode}): {message}");
        }

        private void HandleJoinedRoom()
        {
            IsJoining = false;
            JoinedRoom?.Invoke();
        }

        private void HandleLeftRoom()
        {
            IsLeaving = false;
            LeftRoom?.Invoke();
        }

        private void ResetFlags()
        {
            IsJoining = false;
            IsLeaving = false;
        }
    }
}
