using TowerDefence.Scripts.UI.Base.Popup;
using TowerDefence.Scripts.UI.Base.Windows;

namespace TowerDefence.Scripts.UI.Game.Result
{
    public class ResultWindow : BaseWindow
    {
        private BasePopup _currentPopup;
        public override void Open()
        {
            base.Open();
            UpdatePopups();
        }

        private void UpdatePopups()
        {
            if (_queuePopups.TryDequeue(out var popup))
            {
                _currentPopup = popup;
                CheckOpenBehaviourPopup();
                popup.Open();
            }
            else
            {
                Close();
            }
        }

        private void CheckOpenBehaviourPopup()
        {
            if (_currentPopup.Behaviour.IsClosedEvent)
                _currentPopup.ClosePopup += OnClosePopup;
        }

        private void OnClosePopup(TypePopup typePopup)
        {
            var popup = _currentPopup;
            if (popup == null || popup.Behaviour.Type != typePopup) return;
            _currentPopup = null;
            popup.ClosePopup -= OnClosePopup;
            
            if(popup.Behaviour.IsDestroyed)
                DestroyPopupEvent?.Invoke(typePopup);
            
            UpdatePopups();
        }
    }
}
