using System;
using UnityEngine;

namespace NotionTestwork.Infrastructure.Configuration
{
    [Serializable]
    public sealed class GameConfig
    {
        [Header("Spawn")]
        [SerializeField] private float spawnRetryInterval = 0.25f;
        [SerializeField] private float spawnRetryTimeout = 8f;

        public float SpawnRetryInterval => spawnRetryInterval;

        public float SpawnRetryTimeout => spawnRetryTimeout;

        public void Validate()
        {
            spawnRetryInterval = Mathf.Max(0.05f, spawnRetryInterval);
            spawnRetryTimeout = Mathf.Max(spawnRetryInterval, spawnRetryTimeout);
        }
    }
}
