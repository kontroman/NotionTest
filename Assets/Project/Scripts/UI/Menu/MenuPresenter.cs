using NotionTestwork.Core;
using NotionTestwork.Infrastructure.Bootstrap;
using UnityEngine;

namespace NotionTestwork.UI.Menu
{
    public sealed class MenuPresenter : MonoBehaviour
    {
        [SerializeField] private MenuView view;

        private SessionFlowController sessionFlowController;

        private void Awake()
        {
            var context = ProjectContext.Instance;
            sessionFlowController = context.SessionFlowController;
            view.Initialize(context.LocalizationService);
            view.ConnectClicked += HandleConnectClicked;
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            sessionFlowController.StatusChanged += HandleStatusChanged;
            sessionFlowController.BusyStateChanged += HandleBusyStateChanged;
            sessionFlowController.RefreshStatus();
        }

        private void OnDisable()
        {
            sessionFlowController.StatusChanged -= HandleStatusChanged;
            sessionFlowController.BusyStateChanged -= HandleBusyStateChanged;
        }

        private void OnDestroy()
        {
            view.ConnectClicked -= HandleConnectClicked;
        }

        private void HandleConnectClicked()
        {
            sessionFlowController.StartSession();
        }

        private void HandleStatusChanged(string status)
        {
            view.SetStatus(status);
        }

        private void HandleBusyStateChanged(bool isBusy)
        {
            view.SetConnectInteractable(!isBusy);
        }
    }
}
