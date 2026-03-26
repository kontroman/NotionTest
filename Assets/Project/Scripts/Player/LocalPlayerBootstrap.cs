using Photon.Pun;
using NotionTestwork.Infrastructure.Bootstrap;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class LocalPlayerBootstrap : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private AudioListener audioListener;
        [SerializeField] private Behaviour[] localOnlyBehaviours;
        [SerializeField] private Renderer[] hiddenForLocalPlayer;
        [SerializeField] private CharacterController characterController;

        private PlayerRoot playerRoot;
        private LocalPlayerRegistry localPlayerRegistry;

        public void Initialize(PlayerRoot root, LocalPlayerRegistry registry)
        {
            playerRoot = root;
            localPlayerRegistry = registry;
        }

        public void Apply()
        {
            SetBehavioursState(true);

            if (playerCamera != null)
                playerCamera.enabled = true;

            if (audioListener != null)
                audioListener.enabled = true;

            if (characterController != null)
                characterController.enabled = true;

            for (var i = 0; i < hiddenForLocalPlayer.Length; i++)
            {
                if (hiddenForLocalPlayer[i] != null)
                    hiddenForLocalPlayer[i].enabled = false;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            localPlayerRegistry.Register(playerRoot);

            if (PhotonNetwork.LocalPlayer != null)
                PhotonNetwork.LocalPlayer.TagObject = playerRoot;
        }

        private void OnDestroy()
        {
            if (ProjectContext.HasInstance && localPlayerRegistry != null && playerRoot != null)
                localPlayerRegistry.Unregister(playerRoot);

            if (PhotonNetwork.LocalPlayer != null && ReferenceEquals(PhotonNetwork.LocalPlayer.TagObject, playerRoot))
                PhotonNetwork.LocalPlayer.TagObject = null;
        }

        private void SetBehavioursState(bool isEnabled)
        {
            for (var i = 0; i < localOnlyBehaviours.Length; i++)
            {
                if (localOnlyBehaviours[i] != null)
                    localOnlyBehaviours[i].enabled = isEnabled;
            }
        }
    }
}
