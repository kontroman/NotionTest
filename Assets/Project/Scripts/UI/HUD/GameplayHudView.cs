using TMPro;
using NotionTestwork.Infrastructure.Localization;
using UnityEngine;

namespace NotionTestwork.UI.HUD
{
    public sealed class GameplayHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text collectedText;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_Text statusText;

        private LocalizationService localizationService;

        public void Initialize(LocalizationService localization)
        {
            localizationService = localization;
            ApplyPromptLabel();
        }

        private void Awake()
        {
            ApplyPromptLabel();
        }

        private void OnValidate()
        {
            ApplyPromptLabel();
        }

        public void SetCollected(int collected, int total)
        {
            if (localizationService == null)
            {
                collectedText.text = $"{collected}/{total}";
                return;
            }

            collectedText.text = localizationService.Format(LocalizationKeys.Hud.CollectedFormat, collected, total);
        }

        public void SetPromptVisible(bool isVisible)
        {
            promptText.gameObject.SetActive(isVisible);
        }

        public void SetStatus(string status)
        {
            var visible = !string.IsNullOrWhiteSpace(status);
            statusText.text = status;
            statusText.gameObject.SetActive(visible);
        }

        private void ApplyPromptLabel()
        {
            if (promptText == null || localizationService == null)
                return;

            promptText.text = localizationService.Get(LocalizationKeys.Hud.PromptCollect);
        }
    }
}
