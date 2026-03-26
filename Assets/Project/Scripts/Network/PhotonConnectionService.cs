using System;
using Photon.Pun;
using Photon.Realtime;
using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Network
{
    public sealed class PhotonConnectionService : MonoBehaviour
    {
        private NetworkConfig config;
        private PhotonCallbacksHub callbacksHub;

        public event Action<PhotonConnectionState> StateChanged;
        public event Action<string> ErrorOccurred;

        public PhotonConnectionState State { get; private set; } = PhotonConnectionState.Disconnected;

        public void Initialize(NetworkConfig networkConfig, PhotonCallbacksHub hub)
        {
            config = networkConfig;
            callbacksHub = hub;

            callbacksHub.ConnectedToMaster += HandleConnectedToMaster;
            callbacksHub.Disconnected += HandleDisconnected;

            PhotonNetwork.AutomaticallySyncScene = config.AutomaticallySyncScene;
            PhotonNetwork.SerializationRate = config.SerializationRate;
            PhotonNetwork.SendRate = config.SendRate;
        }

        public bool Connect()
        {
            if (State == PhotonConnectionState.Connecting || State == PhotonConnectionState.Disconnecting)
                return false;

            if (PhotonNetwork.IsConnectedAndReady)
            {
                SetState(PhotonConnectionState.Connected);
                return true;
            }

            if (PhotonNetwork.PhotonServerSettings == null)
            {
                ErrorOccurred?.Invoke("PhotonServerSettings not found.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime))
            {
                ErrorOccurred?.Invoke("PhotonServerSettings.AppIdRealtime is not configured.");
                return false;
            }

            PhotonNetwork.GameVersion = config.GameVersion;
            PhotonNetwork.AutomaticallySyncScene = config.AutomaticallySyncScene;
            PhotonNetwork.SerializationRate = config.SerializationRate;
            PhotonNetwork.SendRate = config.SendRate;
            SetState(PhotonConnectionState.Connecting);

            var didStartConnect = PhotonNetwork.ConnectUsingSettings();
            if (!didStartConnect)
            {
                SetState(PhotonConnectionState.Disconnected);
                ErrorOccurred?.Invoke("Connect request to Photon was rejected.");
            }

            return didStartConnect;
        }

        public bool Disconnect()
        {
            if (State == PhotonConnectionState.Disconnecting || !PhotonNetwork.IsConnected)
                return false;

            SetState(PhotonConnectionState.Disconnecting);
            PhotonNetwork.Disconnect();
            return true;
        }

        private void HandleConnectedToMaster()
        {
            SetState(PhotonConnectionState.Connected);
        }

        private void HandleDisconnected(DisconnectCause cause)
        {
            SetState(PhotonConnectionState.Disconnected);
        }

        private void SetState(PhotonConnectionState newState)
        {
            if (State == newState)
                return;

            State = newState;
            StateChanged?.Invoke(State);
        }
    }
}
