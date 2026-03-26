using System;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using RealtimePlayer = Photon.Realtime.Player;

namespace NotionTestwork.Network
{
    public sealed class PhotonCallbacksHub : MonoBehaviourPunCallbacks, IOnEventCallback
    {
        public event Action ConnectedToMaster;
        public event Action<DisconnectCause> Disconnected;
        public event Action JoinedRoom;
        public event Action LeftRoom;
        public event Action<short, string> JoinRandomFailed;
        public event Action<short, string> CreateRoomFailed;
        public event Action<Hashtable> RoomPropertiesUpdated;
        public event Action<RealtimePlayer, Hashtable> PlayerPropertiesUpdated;
        public event Action<RealtimePlayer> MasterClientSwitched;
        public event Action<EventData> EventReceived;

        public override void OnEnable()
        {
            base.OnEnable();
            PhotonNetwork.AddCallbackTarget(this);
        }

        public override void OnDisable()
        {
            PhotonNetwork.RemoveCallbackTarget(this);
            base.OnDisable();
        }

        public override void OnConnectedToMaster()
        {
            ConnectedToMaster?.Invoke();
        }

        public override void OnDisconnected(DisconnectCause cause)
        {
            Disconnected?.Invoke(cause);
        }

        public override void OnJoinedRoom()
        {
            JoinedRoom?.Invoke();
        }

        public override void OnLeftRoom()
        {
            LeftRoom?.Invoke();
        }

        public override void OnJoinRandomFailed(short returnCode, string message)
        {
            JoinRandomFailed?.Invoke(returnCode, message);
        }

        public override void OnCreateRoomFailed(short returnCode, string message)
        {
            CreateRoomFailed?.Invoke(returnCode, message);
        }

        public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            RoomPropertiesUpdated?.Invoke(propertiesThatChanged);
        }

        public override void OnPlayerPropertiesUpdate(RealtimePlayer targetPlayer, Hashtable changedProps)
        {
            PlayerPropertiesUpdated?.Invoke(targetPlayer, changedProps);
        }

        public override void OnMasterClientSwitched(RealtimePlayer newMasterClient)
        {
            MasterClientSwitched?.Invoke(newMasterClient);
        }

        public void OnEvent(EventData photonEvent)
        {
            EventReceived?.Invoke(photonEvent);
        }
    }
}
