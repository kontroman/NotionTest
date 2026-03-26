using Photon.Pun;
using NotionTestwork.Gameplay.Tools;
using NotionTestwork.Infrastructure.Bootstrap;
using UnityEngine;

namespace NotionTestwork.Player
{
    [RequireComponent(typeof(PhotonView))]
    public sealed class PlayerRoot : MonoBehaviourPun
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private PlayerMovementController movementController;
        [SerializeField] private PlayerNetworkView playerNetworkView;
        [SerializeField] private PlayerInteractionController interactionController;
        [SerializeField] private PlayerToolController toolController;
        [SerializeField] private LocalPlayerBootstrap localPlayerBootstrap;
        [SerializeField] private RemotePlayerBootstrap remotePlayerBootstrap;
        [SerializeField] private MetalDetectorController metalDetectorController;
        [SerializeField] private MetalDetectorView metalDetectorView;
        [SerializeField] private MetalDetectorNetworkSync metalDetectorNetworkSync;

        public PlayerInteractionController InteractionController => interactionController;

        private void Awake()
        {
            var context = ProjectContext.Instance;

            // Тут bootstrap довольно прямолинейный: сначала конфиги/сервисы, потом уже локальный или удаленный режим.
            playerInput.Initialize(context.PlayerConfig);
            movementController.Initialize(context.PlayerConfig, playerInput);
            playerNetworkView.Initialize(movementController, movementController.LookPivot);
            interactionController.Initialize(
                context.GameplayConfig,
                playerInput,
                context.ArtifactCollectionService,
                movementController.LookPivot);
            toolController.Initialize(context.ToolConfig, playerInput, metalDetectorController);
            metalDetectorNetworkSync.Initialize(metalDetectorController, photonView, context.PhotonCallbacksHub);
            metalDetectorView.Initialize(context.ToolConfig, metalDetectorController);
            localPlayerBootstrap.Initialize(this, context.LocalPlayerRegistry);
        }

        private void Start()
        {
            if (photonView.IsMine)
            {
                // Локальный игрок включает все input/camera штуки сам, ремоутам это не надо вообще
                localPlayerBootstrap.Apply();
                return;
            }

            // Для ремоута оставляем только визуал и сетевую репликацию, остальное выключаем.
            remotePlayerBootstrap.Apply();
        }

    }
}
