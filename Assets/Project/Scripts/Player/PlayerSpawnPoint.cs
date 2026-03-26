using System.Collections.Generic;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class PlayerSpawnPoint : MonoBehaviour
    {
        private static readonly List<PlayerSpawnPoint> RegisteredPoints = new List<PlayerSpawnPoint>(8);

        public Vector3 Position => transform.position;

        public Quaternion Rotation => transform.rotation;

        public static int Count => RegisteredPoints.Count;

        public static PlayerSpawnPoint GetPoint(int index)
        {
            return RegisteredPoints[index];
        }

        private void OnEnable()
        {
            if (!RegisteredPoints.Contains(this))
                RegisteredPoints.Add(this);
        }

        private void OnDisable()
        {
            RegisteredPoints.Remove(this);
        }
    }
}
