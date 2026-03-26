using System;
using UnityEngine;

namespace NotionTestwork.Gameplay.Artifacts
{
    [Serializable]
    public struct ArtifactId
    {
        [SerializeField] private int value;

        public int Value => value;
    }
}
