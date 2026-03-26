using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using NotionTestwork.Network;
using UnityEngine;

namespace NotionTestwork.Gameplay.Artifacts
{
    public sealed class ArtifactCollectionService : MonoBehaviour
    {
        private PhotonCallbacksHub callbacksHub;
        private RoomStateRepository roomStateRepository;

        public void Initialize(PhotonCallbacksHub hub, RoomStateRepository repository)
        {
            callbacksHub = hub;
            roomStateRepository = repository;
            callbacksHub.EventReceived += HandleEventReceived;
        }

        public bool RequestCollection(int artifactId)
        {
            var canSendRequest = PhotonNetwork.InRoom;

            if (!canSendRequest || artifactId < 0)
                return false;

            var snapshot = roomStateRepository.CurrentSnapshot;

            if (snapshot.MatchState == NotionTestwork.Core.MatchState.Completed)
                return false;

            var raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.MasterClient };

            var requestSent = PhotonNetwork.RaiseEvent(
                PhotonRaiseEventCodes.ArtifactCollectRequest,
                artifactId,
                raiseEventOptions,
                SendOptions.SendReliable);

            return requestSent;
        }

        private void HandleEventReceived(EventData eventData)
        {
            if (eventData.Code != PhotonRaiseEventCodes.ArtifactCollectRequest || !PhotonNetwork.IsMasterClient)
                return;

            if (eventData.CustomData is int artifactId)
                roomStateRepository.TryCollectArtifact(artifactId, eventData.Sender);
        }
    }
}
