using System;
using System.Collections;
using Photon.Pun;
using NotionTestwork.Infrastructure.Configuration;
using NotionTestwork.Infrastructure.Localization;
using NotionTestwork.Infrastructure.SceneManagement;
using NotionTestwork.Network;
using UnityEngine;

namespace NotionTestwork.Core
{
    public sealed class MatchFlowController : MonoBehaviour
    {
        private GameplayConfig gameplayConfig;
        private LocalizationService localizationService;
        private RoomStateRepository roomStateRepository;
        private PhotonRoomService roomService;
        private SceneNavigator sceneNavigator;
        private Coroutine completionRoutine;

        public event Action<string> MatchCompletionStarted;

        public void Initialize(
            GameplayConfig config,
            RoomStateRepository repository,
            PhotonRoomService photonRoomService,
            SceneNavigator navigator,
            LocalizationService localization)
        {
            gameplayConfig = config;
            roomStateRepository = repository;
            roomService = photonRoomService;
            sceneNavigator = navigator;
            localizationService = localization;

            roomStateRepository.MatchStateChanged += HandleMatchStateChanged;
            roomService.LeftRoom += HandleLeftRoom;
        }

        private void HandleMatchStateChanged(MatchState matchState)
        {
            if (matchState != MatchState.Completed || completionRoutine != null)
                return;

            completionRoutine = StartCoroutine(HandleMatchCompleted());
        }

        private IEnumerator HandleMatchCompleted()
        {
            MatchCompletionStarted?.Invoke(Localize(LocalizationKeys.Match.CompletedMessage));

            var totalDelay = gameplayConfig.MatchCompletionDelay + gameplayConfig.ReturnToMenuDelay;
            yield return new WaitForSeconds(totalDelay);

            if (PhotonNetwork.InRoom)
                roomService.LeaveRoom();
            else
                sceneNavigator.LoadMenuScene();
        }

        private void HandleLeftRoom()
        {
            if (completionRoutine == null)
                return;

            StopCoroutine(completionRoutine);
            completionRoutine = null;
        }

        private string Localize(string key)
        {
            return localizationService != null ? localizationService.Get(key) : key;
        }
    }
}
