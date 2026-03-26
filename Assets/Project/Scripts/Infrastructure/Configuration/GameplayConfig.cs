using UnityEngine;

namespace NotionTestwork.Infrastructure.Configuration
{
    [CreateAssetMenu(
        fileName = "GameplayConfig",
        menuName = "Project/Configuration/Gameplay Config")]
    public sealed class GameplayConfig : ScriptableObject
    {
        [SerializeField] private int totalArtifactCount = 5;
        [SerializeField] private float interactionDistance = 2f;
        [SerializeField] private float matchCompletionDelay = 1.5f;
        [SerializeField] private float returnToMenuDelay = 1.5f;
        [SerializeField] private float artifactDetectionRadius = 1.2f;

        public int TotalArtifactCount => totalArtifactCount;

        public float InteractionDistance => interactionDistance;

        public float MatchCompletionDelay => matchCompletionDelay;

        public float ReturnToMenuDelay => returnToMenuDelay;

        public float ArtifactDetectionRadius => artifactDetectionRadius;

        private void OnValidate()
        {
            totalArtifactCount = Mathf.Max(1, totalArtifactCount);
            interactionDistance = Mathf.Max(0.25f, interactionDistance);
            matchCompletionDelay = Mathf.Max(0f, matchCompletionDelay);
            returnToMenuDelay = Mathf.Max(0f, returnToMenuDelay);
            artifactDetectionRadius = Mathf.Max(0.1f, artifactDetectionRadius);
        }
    }
}
