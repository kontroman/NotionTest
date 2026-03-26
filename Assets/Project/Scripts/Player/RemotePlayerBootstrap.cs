using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class RemotePlayerBootstrap : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private AudioListener audioListener;
        [SerializeField] private Behaviour[] localOnlyBehaviours;
        [SerializeField] private CharacterController characterController;

        public void Apply()
        {
            if (playerCamera != null)
                playerCamera.enabled = false;

            if (audioListener != null)
                audioListener.enabled = false;

            for (var i = 0; i < localOnlyBehaviours.Length; i++)
            {
                if (localOnlyBehaviours[i] != null)
                    localOnlyBehaviours[i].enabled = false;
            }

            if (characterController != null)
                characterController.enabled = false;
        }
    }
}
