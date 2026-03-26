using System;
using Photon.Pun;
using NotionTestwork.Infrastructure.Configuration;
using NotionTestwork.Infrastructure.Localization;
using NotionTestwork.Infrastructure.SceneManagement;
using NotionTestwork.Network;
using UnityEngine;

namespace NotionTestwork.Core
{
    public sealed class SessionFlowController : MonoBehaviour
    {
        private NetworkConfig networkConfig;
        private LocalizationService localizationService;
        private PhotonConnectionService connectionService;
        private PhotonRoomService roomService;
        private SceneNavigator sceneNavigator;

        private bool startSessionRequested;
        private bool isBusy;

        public event Action<string> StatusChanged;
        public event Action<bool> BusyStateChanged;

        public string CurrentStatus { get; private set; } = string.Empty;

        public bool CanStartSession => !isBusy && !PhotonNetwork.InRoom;

        public void Initialize(
            NetworkConfig config,
            PhotonConnectionService photonConnectionService,
            PhotonRoomService photonRoomService,
            SceneNavigator navigator,
            LocalizationService localization)
        {
            networkConfig = config;
            connectionService = photonConnectionService;
            roomService = photonRoomService;
            sceneNavigator = navigator;
            localizationService = localization;
            CurrentStatus = Localize(LocalizationKeys.SessionStatus.Disconnected);

            connectionService.StateChanged += HandleConnectionStateChanged;
            connectionService.ErrorOccurred += HandleError;
            roomService.JoinStarted += () => SetStatusByKey(LocalizationKeys.SessionStatus.JoiningRoom);
            roomService.JoinedRoom += HandleJoinedRoom;
            roomService.JoinFailed += HandleJoinFailed;
            roomService.LeavingRoom += HandleLeavingRoom;
            roomService.LeftRoom += HandleLeftRoom;
        }

        public void StartSession()
        {
            if (!CanStartSession)
                return;

            startSessionRequested = true;
            SetBusy(true);

            var alreadyConnected = PhotonNetwork.IsConnectedAndReady;

            if (alreadyConnected)
            {
                SetStatusByKey(LocalizationKeys.SessionStatus.JoiningRoom);
                var joinStarted = roomService.JoinRandomOrCreateRoom();

                if (!joinStarted)
                {
                    SetBusy(false);
                    startSessionRequested = false;
                }

                return;
            }

            SetStatusByKey(LocalizationKeys.SessionStatus.Connecting);
            var connectStarted = connectionService.Connect();

            if (!connectStarted)
            {
                SetBusy(false);
                startSessionRequested = false;
            }
        }

        public void ReturnToMenu()
        {
            SetStatusByKey(LocalizationKeys.SessionStatus.LeavingRoom);

            var inRoom = PhotonNetwork.InRoom;

            if (inRoom)
            {
                SetBusy(true);
                roomService.LeaveRoom();
                return;
            }

            SetBusy(false);
            sceneNavigator.LoadMenuScene();
            SetStatusByKey(LocalizationKeys.SessionStatus.Disconnected);
        }

        public void RefreshStatus()
        {
            StatusChanged?.Invoke(CurrentStatus);
            BusyStateChanged?.Invoke(!CanStartSession);
        }

        private void HandleConnectionStateChanged(PhotonConnectionState state)
        {
            if (state == PhotonConnectionState.Disconnected)
            {
                if (!PhotonNetwork.InRoom)
                    SetStatusByKey(LocalizationKeys.SessionStatus.Disconnected);

                SetBusy(false);
                startSessionRequested = false;
                return;
            }

            if (state == PhotonConnectionState.Connecting)
            {
                SetStatusByKey(LocalizationKeys.SessionStatus.Connecting);
                return;
            }

            if (state == PhotonConnectionState.Connected)
            {
                SetStatusByKey(LocalizationKeys.SessionStatus.Connected);

                if (startSessionRequested && !PhotonNetwork.InRoom)
                    roomService.JoinRandomOrCreateRoom();

                return;
            }

            if (state == PhotonConnectionState.Disconnecting)
                SetStatusByKey(LocalizationKeys.SessionStatus.LeavingRoom);
        }

        private void HandleJoinedRoom()
        {
            startSessionRequested = false;
            SetBusy(false);

            var isMasterClient = PhotonNetwork.IsMasterClient;

            if (isMasterClient)
            {
                SetStatusByKey(LocalizationKeys.SessionStatus.LoadingGame);
                PhotonNetwork.LoadLevel(networkConfig.GameSceneName);
                return;
            }

            SetStatusByKey(LocalizationKeys.SessionStatus.Connected);
        }

        private void HandleJoinFailed(string message)
        {
            SetBusy(false);
            startSessionRequested = false;
            SetStatusRaw(message);
        }

        private void HandleLeavingRoom()
        {
            SetStatusByKey(LocalizationKeys.SessionStatus.LeavingRoom);
        }

        private void HandleLeftRoom()
        {
            SetBusy(false);
            sceneNavigator.LoadMenuScene();
            SetStatusByKey(LocalizationKeys.SessionStatus.Disconnected);
        }

        private void HandleError(string errorMessage)
        {
            SetBusy(false);
            startSessionRequested = false;
            SetStatusRaw(errorMessage);
        }

        private void SetStatusByKey(string key)
        {
            SetStatusRaw(Localize(key));
        }

        private void SetStatusRaw(string status)
        {
            if (CurrentStatus == status)
                return;

            CurrentStatus = status;
            StatusChanged?.Invoke(CurrentStatus);
        }

        private void SetBusy(bool busy)
        {
            if (isBusy == busy)
                return;

            isBusy = busy;
            BusyStateChanged?.Invoke(!CanStartSession);
        }

        private string Localize(string key)
        {
            return localizationService != null ? localizationService.Get(key) : key;
        }
    }
}
