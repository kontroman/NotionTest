using NotionTestwork.Core;
using NotionTestwork.Infrastructure.Bootstrap;
using NotionTestwork.Network;
using NotionTestwork.Player;
using UnityEngine;

namespace NotionTestwork.UI.HUD
{
    public sealed class GameplayHudPresenter : MonoBehaviour
    {
        [SerializeField] private GameplayHudView view;

        private RoomStateRepository roomStateRepository;
        private LocalPlayerRegistry localPlayerRegistry;
        private MatchFlowController matchFlowController;
        private PlayerInteractionController currentInteractionController;

        private void Awake()
        {
            var context = ProjectContext.Instance;
            roomStateRepository = context.RoomStateRepository;
            localPlayerRegistry = context.LocalPlayerRegistry;
            matchFlowController = context.MatchFlowController;
            view.Initialize(context.LocalizationService);
        }

        private void OnEnable()
        {
            roomStateRepository.StateChanged += HandleStateChanged;
            localPlayerRegistry.LocalPlayerChanged += HandleLocalPlayerChanged;
            matchFlowController.MatchCompletionStarted += HandleMatchCompletionStarted;

            //при включении руками проталкиваем текущее состояние, чтобы худ не мигал пустыми значениями
            HandleStateChanged(roomStateRepository.CurrentSnapshot);
            HandleLocalPlayerChanged(localPlayerRegistry.LocalPlayer);
            view.SetStatus(string.Empty);
        }

        private void OnDisable()
        {
            roomStateRepository.StateChanged -= HandleStateChanged;
            localPlayerRegistry.LocalPlayerChanged -= HandleLocalPlayerChanged;
            matchFlowController.MatchCompletionStarted -= HandleMatchCompletionStarted;
            BindInteractionController(null);
        }

        private void HandleStateChanged(NotionTestwork.Core.RoomStateSnapshot snapshot)
        {
            view.SetCollected(snapshot.CollectedCount, snapshot.TotalArtifacts);
        }

        private void HandleLocalPlayerChanged(PlayerRoot playerRoot)
        {
            BindInteractionController(playerRoot != null ? playerRoot.InteractionController : null);
        }

        private void BindInteractionController(PlayerInteractionController interactionController)
        {
            if (currentInteractionController != null)
            {
                currentInteractionController.InteractionAvailabilityChanged -= HandleInteractionAvailabilityChanged;
            }

            currentInteractionController = interactionController;

            if (currentInteractionController != null)
            {
                //только на локального игрока
                currentInteractionController.InteractionAvailabilityChanged += HandleInteractionAvailabilityChanged;
            }
            else
            {
                view.SetPromptVisible(false);
            }
        }

        private void HandleInteractionAvailabilityChanged(bool canInteract)
        {
            view.SetPromptVisible(canInteract);
        }

        private void HandleMatchCompletionStarted(string message)
        {
            view.SetStatus(message);
        }
    }
}
