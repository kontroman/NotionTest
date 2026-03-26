using Photon.Pun;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class PlayerNetworkView : MonoBehaviourPun, IPunObservable
    {
        [SerializeField] private Transform lookPivot;
        [SerializeField] private PlayerMovementController movementController;
        [SerializeField] private float positionLerpSpeed = 12f;
        [SerializeField] private float rotationLerpSpeed = 16f;

        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private float targetLookPitch;

        public void Initialize(PlayerMovementController controller, Transform pivot)
        {
            movementController = controller;
            lookPivot = pivot;
            targetPosition = transform.position;
            targetRotation = transform.rotation;
        }

        private void Awake()
        {
            targetPosition = transform.position;
            targetRotation = transform.rotation;
        }

        private void Update()
        {
            if (photonView.IsMine)
                return;

            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * positionLerpSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationLerpSpeed);
            var targetLookRotation = Quaternion.Euler(targetLookPitch, 0f, 0f);
            lookPivot.localRotation = Quaternion.Slerp(lookPivot.localRotation, targetLookRotation, Time.deltaTime * rotationLerpSpeed);
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(transform.position);
                stream.SendNext(transform.rotation);
                stream.SendNext(movementController.LookPitch);
                return;
            }

            targetPosition = (Vector3)stream.ReceiveNext();
            targetRotation = (Quaternion)stream.ReceiveNext();
            targetLookPitch = (float)stream.ReceiveNext();
        }
    }
}
