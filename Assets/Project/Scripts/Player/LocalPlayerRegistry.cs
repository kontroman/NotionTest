using System;
using UnityEngine;

namespace NotionTestwork.Player
{
    public sealed class LocalPlayerRegistry : MonoBehaviour
    {
        public event Action<PlayerRoot> LocalPlayerChanged;

        public PlayerRoot LocalPlayer { get; private set; }

        public void Register(PlayerRoot playerRoot)
        {
            if (LocalPlayer == playerRoot)
                return;

            LocalPlayer = playerRoot;
            LocalPlayerChanged?.Invoke(LocalPlayer);
        }

        public void Unregister(PlayerRoot playerRoot)
        {
            if (LocalPlayer != playerRoot)
                return;

            LocalPlayer = null;
            LocalPlayerChanged?.Invoke(null);
        }
    }
}
