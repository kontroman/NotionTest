using NotionTestwork.Infrastructure.Bootstrap;
using NotionTestwork.Network;
using UnityEngine;

namespace NotionTestwork.Gameplay.Artifacts
{
    public sealed class ArtifactView : MonoBehaviour
    {
        [SerializeField] private ArtifactId artifactId;
        [SerializeField] private GameObject visualRoot;
        [SerializeField] private Collider interactionCollider;

        private RoomStateRepository roomStateRepository;

        public int ArtifactIndex => artifactId.Value;

        public bool IsCollected { get; private set; }

        private void OnEnable()
        {
            if (!ProjectContext.HasInstance)
                return;

            roomStateRepository = ProjectContext.Instance.RoomStateRepository;
            roomStateRepository.StateChanged += HandleStateChanged;
            ApplyState(roomStateRepository.CurrentSnapshot.IsArtifactCollected(ArtifactIndex));
        }

        private void OnDisable()
        {
            if (roomStateRepository == null)
                return;

            roomStateRepository.StateChanged -= HandleStateChanged;
            roomStateRepository = null;
        }

        private void OnValidate()
        {
            if (visualRoot == null && transform.childCount > 0)
                visualRoot = transform.GetChild(0).gameObject;
        }

        private void HandleStateChanged(NotionTestwork.Core.RoomStateSnapshot snapshot)
        {
            ApplyState(snapshot.IsArtifactCollected(ArtifactIndex));
        }

        private void ApplyState(bool isCollected)
        {
            IsCollected = isCollected;

            if (visualRoot != null)
                visualRoot.SetActive(!IsCollected);

            if (interactionCollider != null)
                interactionCollider.enabled = !IsCollected;
        }
    }
}
