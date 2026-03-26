using System;
using NotionTestwork.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NotionTestwork.UI.Menu
{
    public sealed class MenuView : MonoBehaviour
    {
        [SerializeField] private Button connectButton;
        [SerializeField] private TMP_Text statusText;

        private LocalizationService localizationService;

        public event Action ConnectClicked;

        public void Initialize(LocalizationService localization)
        {
            localizationService = localization;
            ApplyDefaults();
        }

        private void Awake()
        {
            ApplyDefaults();
            connectButton.onClick.AddListener(HandleConnectClicked);
        }

        private void OnValidate()
        {
            ApplyDefaults();
        }

        private void OnDestroy()
        {
            connectButton.onClick.RemoveListener(HandleConnectClicked);
        }

        public void SetStatus(string status)
        {
            statusText.text = status;
        }

        public void SetConnectInteractable(bool isInteractable)
        {
            connectButton.interactable = isInteractable;
        }

        private void HandleConnectClicked()
        {
            ConnectClicked?.Invoke();
        }

        private void ApplyDefaults()
        {
            if (localizationService == null || !string.IsNullOrWhiteSpace(statusText.text))
                return;

            statusText.text = localizationService.Get(LocalizationKeys.SessionStatus.Disconnected);
        }
    }
}
