using ExitGames.Client.Photon;
using Photon.Pun;
using NotionTestwork.Network;
using UnityEngine;
using RealtimePlayer = Photon.Realtime.Player;

namespace NotionTestwork.Gameplay.Tools
{
    public sealed class MetalDetectorNetworkSync : MonoBehaviour
    {
        [SerializeField] private MetalDetectorController controller;

        private PhotonView photonView;
        private PhotonCallbacksHub callbacksHub;
        private bool isInitialized;

        public void Initialize(MetalDetectorController metalDetectorController, PhotonView ownerPhotonView, PhotonCallbacksHub hub)
        {
            controller = metalDetectorController;
            photonView = ownerPhotonView;
            callbacksHub = hub;

            callbacksHub.PlayerPropertiesUpdated += HandlePlayerPropertiesUpdated;
            controller.StateChanged += HandleLocalStateChanged;
            isInitialized = true;

            var owner = photonView.Owner;

            if (owner != null)
                ApplyFromPlayerProperties(owner);

            PublishLocalState();
        }

        private void OnDisable()
        {
            if (!isInitialized)
                return;

            callbacksHub.PlayerPropertiesUpdated -= HandlePlayerPropertiesUpdated;
            controller.StateChanged -= HandleLocalStateChanged;
            isInitialized = false;
        }

        private void HandleLocalStateChanged(bool _)
        {
            if (!photonView.IsMine)
                return;

            PublishLocalState();
        }

        private void HandlePlayerPropertiesUpdated(RealtimePlayer targetPlayer, Hashtable changedProps)
        {
            if (photonView.IsMine)
                return;

            var owner = photonView.Owner;

            if (targetPlayer.ActorNumber != owner.ActorNumber || !changedProps.ContainsKey(PhotonPlayerPropertyKeys.ToolActive))
                return;

            ApplyFromPlayerProperties(targetPlayer);
        }

        private void ApplyFromPlayerProperties(RealtimePlayer player)
        {
            var isActive = player.CustomProperties.TryGetValue(PhotonPlayerPropertyKeys.ToolActive, out var rawValue)
                && rawValue is bool boolValue
                && boolValue;

            controller.SetActive(isActive);
        }

        private void PublishLocalState()
        {
            if (!photonView.IsMine || !PhotonNetwork.InRoom)
                return;

            var customProperties = new Hashtable();
            customProperties[PhotonPlayerPropertyKeys.ToolActive] = controller.IsActive;
            PhotonNetwork.LocalPlayer.SetCustomProperties(customProperties);
        }
    }
}
