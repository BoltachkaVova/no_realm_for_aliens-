using TowerDefence.Scripts.UI.Base.Popup;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Game.Result
{
    public abstract class ResultPopup : BasePopup
    {
        [SerializeField] private Button lobbyButton;

        public TypeResultAction SelectedAction { get; private set; }
        
        public void Prepare(bool canGoToLobby)
        {
            SelectedAction = TypeResultAction.Continue;
            lobbyButton.gameObject.SetActive(canGoToLobby);
        }

        protected override void Awake()
        {
            base.Awake();
            if(lobbyButton != null)
                lobbyButton.onClick.AddListener(OnLobbyClicked);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if(lobbyButton != null)
                lobbyButton.onClick.RemoveListener(OnLobbyClicked);
        }

        private void OnLobbyClicked()
        {
            if (IsClosed)
                return;

            SelectedAction = TypeResultAction.GoToLobby;
            Close();
        }
    }
}