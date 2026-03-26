using System;
using UnityEngine;

namespace NotionTestwork.Gameplay.Tools
{
    public sealed class MetalDetectorController : MonoBehaviour
    {
        public event Action<bool> StateChanged;

        public bool IsActive { get; private set; }

        public ToolState State => IsActive ? ToolState.Active : ToolState.Inactive;

        public void Toggle()
        {
            SetActive(!IsActive);
        }

        public void SetActive(bool isActive)
        {
            if (IsActive == isActive)
                return;

            IsActive = isActive;
            StateChanged?.Invoke(IsActive);
        }
    }
}
