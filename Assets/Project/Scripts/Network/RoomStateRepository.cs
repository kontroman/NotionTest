using System;
using ExitGames.Client.Photon;
using Photon.Pun;
using NotionTestwork.Common.Utilities;
using NotionTestwork.Core;
using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Network
{
    public sealed class RoomStateRepository : MonoBehaviour
    {
        private GameplayConfig config;
        private PhotonCallbacksHub callbacksHub;
        private RoomStateSnapshot currentSnapshot;

        public event Action<RoomStateSnapshot> StateChanged;
        public event Action<MatchState> MatchStateChanged;
        public event Action<int, int> CollectedCountChanged;

        public RoomStateSnapshot CurrentSnapshot => currentSnapshot;

        public void Initialize(GameplayConfig gameplayConfig, PhotonCallbacksHub hub)
        {
            config = gameplayConfig;
            callbacksHub = hub;
            currentSnapshot = CreateDefaultSnapshot();

            callbacksHub.JoinedRoom += HandleJoinedRoom;
            callbacksHub.LeftRoom += HandleLeftRoom;
            callbacksHub.RoomPropertiesUpdated += _ => RefreshFromRoomProperties();
            callbacksHub.MasterClientSwitched += _ => EnsureInitialized();
            callbacksHub.Disconnected += _ => ResetLocalState();
        }

        public bool IsArtifactCollected(int artifactId)
        {
            return currentSnapshot.IsArtifactCollected(artifactId);
        }

        public bool TryCollectArtifact(int artifactId, int collectorActorNumber)
        {
            if (!PhotonNetwork.IsMasterClient || !PhotonNetwork.InRoom)
                return false;

            if (artifactId < 0 || artifactId >= config.TotalArtifactCount)
                return false;

            var states = CloneStates(currentSnapshot.ArtifactStates, config.TotalArtifactCount);

            if (states[artifactId] || currentSnapshot.MatchState == MatchState.Completed)
                return false;

            states[artifactId] = true;
            var collectedCount = ArtifactStateCodec.CountCollected(states);
            var matchState = collectedCount >= config.TotalArtifactCount
                ? MatchState.Completed
                : MatchState.InProgress;

            var properties = new Hashtable
            {
                { PhotonRoomPropertyKeys.MatchState, (int)matchState },
                { PhotonRoomPropertyKeys.CollectedCount, collectedCount },
                { PhotonRoomPropertyKeys.ArtifactStates, ArtifactStateCodec.Encode(states, config.TotalArtifactCount) },
            };

            //чтобы поздно вошедшие тоже увидели корректное состояние
            ApplyState(matchState, collectedCount, states);
            PhotonNetwork.CurrentRoom.SetCustomProperties(properties);

            if (matchState == MatchState.Completed)
            {
                PhotonNetwork.CurrentRoom.IsOpen = false;
                PhotonNetwork.CurrentRoom.IsVisible = false;
            }

            return true;
        }

        public void EnsureInitialized()
        {
            if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient)
            {
                return;
            }

            // TODO: тут еще по хорошему проверять сценарий reconnect/rejoin
            var roomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

            if (roomProperties == null
                || !roomProperties.ContainsKey(PhotonRoomPropertyKeys.MatchState)
                || !roomProperties.ContainsKey(PhotonRoomPropertyKeys.CollectedCount)
                || !roomProperties.ContainsKey(PhotonRoomPropertyKeys.ArtifactStates))
            {
                var states = new bool[config.TotalArtifactCount];

                var properties = new Hashtable
                {
                    { PhotonRoomPropertyKeys.MatchState, (int)MatchState.InProgress },
                    { PhotonRoomPropertyKeys.CollectedCount, 0 },
                    { PhotonRoomPropertyKeys.ArtifactStates, ArtifactStateCodec.Encode(states, config.TotalArtifactCount) },
                };

                ApplyState(MatchState.InProgress, 0, states);
                PhotonNetwork.CurrentRoom.SetCustomProperties(properties);
                return;
            }

            RefreshFromRoomProperties();
        }

        private void HandleJoinedRoom()
        {
            EnsureInitialized();
            RefreshFromRoomProperties();
        }

        private void HandleLeftRoom()
        {
            ResetLocalState();
        }

        private void RefreshFromRoomProperties()
        {
            if (!PhotonNetwork.InRoom || PhotonNetwork.CurrentRoom == null)
                return;

            var properties = PhotonNetwork.CurrentRoom.CustomProperties;

            if (properties == null || properties.Count == 0)
            {
                if (PhotonNetwork.IsMasterClient)
                    EnsureInitialized();

                return;
            }

            var encodedStates = properties.TryGetValue(PhotonRoomPropertyKeys.ArtifactStates, out var rawStates)
                ? rawStates as string
                : string.Empty;

            var states = ArtifactStateCodec.Decode(encodedStates, config.TotalArtifactCount);
            var collectedCount = properties.TryGetValue(PhotonRoomPropertyKeys.CollectedCount, out var rawCollected)
                ? Convert.ToInt32(rawCollected)
                : ArtifactStateCodec.CountCollected(states);
            var matchState = properties.TryGetValue(PhotonRoomPropertyKeys.MatchState, out var rawMatchState)
                ? (MatchState)Convert.ToInt32(rawMatchState)
                : MatchState.Waiting;

            ApplyState(matchState, collectedCount, states);
        }

        private void ResetLocalState()
        {
            ApplyState(MatchState.Waiting, 0, new bool[config.TotalArtifactCount]);
        }

        private void ApplyState(MatchState matchState, int collectedCount, bool[] states)
        {
            states ??= new bool[config.TotalArtifactCount];

            var previousSnapshot = currentSnapshot;
            var stateChanged = HasStateChanged(previousSnapshot, matchState, collectedCount, states);

            if (!stateChanged)
                return;

            currentSnapshot = new RoomStateSnapshot(
                matchState,
                Mathf.Clamp(collectedCount, 0, config.TotalArtifactCount),
                config.TotalArtifactCount,
                CloneStates(states, config.TotalArtifactCount));

            if (previousSnapshot.MatchState != currentSnapshot.MatchState)
                MatchStateChanged?.Invoke(currentSnapshot.MatchState);

            if (previousSnapshot.CollectedCount != currentSnapshot.CollectedCount)
                CollectedCountChanged?.Invoke(currentSnapshot.CollectedCount, currentSnapshot.TotalArtifacts);

            StateChanged?.Invoke(currentSnapshot);
        }

        private RoomStateSnapshot CreateDefaultSnapshot()
        {
            return new RoomStateSnapshot(MatchState.Waiting, 0, config.TotalArtifactCount, Array.Empty<bool>());
        }

        private static bool HasStateChanged(RoomStateSnapshot snapshot, MatchState matchState, int collectedCount, bool[] states)
        {
            if (snapshot.MatchState != matchState || snapshot.CollectedCount != collectedCount || snapshot.ArtifactStates.Length != states.Length)
                return true;

            for (var i = 0; i < states.Length; i++)
            {
                if (snapshot.ArtifactStates[i] != states[i])
                    return true;
            }

            return false;
        }

        private static bool[] CloneStates(bool[] source, int length)
        {
            var result = new bool[Mathf.Max(0, length)];

            if (source == null)
                return result;

            Array.Copy(source, result, Mathf.Min(source.Length, result.Length));
            return result;
        }
    }
}
