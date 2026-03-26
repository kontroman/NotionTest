using System;
using System.Collections.Generic;
using NotionTestwork.Gameplay.Artifacts;
using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class PlayerInteractionController : MonoBehaviour
    {
        private readonly Collider[] resultsBuffer = new Collider[16];
        private readonly Dictionary<Collider, ArtifactView> artifactCache = new Dictionary<Collider, ArtifactView>(32);

        [SerializeField] private Transform interactionOrigin;

        private GameplayConfig gameplayConfig;
        private PlayerInput playerInput;
        private ArtifactCollectionService artifactCollectionService;
        private ArtifactView currentTarget;

        public event Action<bool> InteractionAvailabilityChanged;

        public void Initialize(
            GameplayConfig config,
            PlayerInput input,
            ArtifactCollectionService collectionService,
            Transform origin)
        {
            gameplayConfig = config;
            playerInput = input;
            artifactCollectionService = collectionService;
            interactionOrigin = origin;
            artifactCache.Clear();
        }

        private void Update()
        {
            var nextTarget = FindClosestArtifact();

            if (currentTarget != nextTarget)
            {
                currentTarget = nextTarget;
                InteractionAvailabilityChanged?.Invoke(currentTarget != null);
            }

            if (currentTarget != null && playerInput.ConsumeInteractionPressed())
                artifactCollectionService.RequestCollection(currentTarget.ArtifactIndex);
        }

        private ArtifactView FindClosestArtifact()
        {
            var hitCount = Physics.OverlapSphereNonAlloc(
                interactionOrigin.position,
                gameplayConfig.ArtifactDetectionRadius,
                resultsBuffer);

            ArtifactView closestArtifact = null;
            var closestDistance = gameplayConfig.InteractionDistance;

            for (var i = 0; i < hitCount; i++)
            {
                var hitCollider = resultsBuffer[i];
                if (!artifactCache.TryGetValue(hitCollider, out var artifactView))
                {
                    artifactView = hitCollider.GetComponentInParent<ArtifactView>();
                    artifactCache[hitCollider] = artifactView;
                }

                if (artifactView == null || artifactView.IsCollected)
                    continue;

                var distance = Vector3.Distance(interactionOrigin.position, artifactView.transform.position);

                if (distance > closestDistance)
                    continue;

                closestDistance = distance;
                closestArtifact = artifactView;
            }

            return closestArtifact;
        }
    }
}
