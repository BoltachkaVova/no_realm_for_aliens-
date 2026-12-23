using System;
using TowerDefence.Scripts.UI.Base.Popup;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Game.Popups
{
    public class RestartLevelConfirmPopup : BasePopup
    {
        [SerializeField] private Button restartLevelButton;
        
        public event Action Confirmed;
        public override void Construct(params object[] objects) { }
        
        private void OnEnable()
        {
            restartLevelButton.onClick.AddListener(OnRestartLevelClick);
        }

        private void OnDisable()
        {
            restartLevelButton.onClick.RemoveListener(OnRestartLevelClick);
        }

        private void OnRestartLevelClick()
        {
            if (IsClosed) return;
            var confirmed = Confirmed;
            Close();
            confirmed?.Invoke();
        }
    }
}