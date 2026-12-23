using System;
using TowerDefence.Scripts.UI.Base.Popup;
using TowerDefence.Scripts.UI.Base.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Game
{
    public class GameWindow : BaseWindow
    {
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button restartButton;
        
        private BasePopup _currentPopup;
        
        public event Action<BasePopup> PopupOpened;
        public event Action<BasePopup> PopupClosed;
        
        public event Action SettingsClicked;
        public event Action RestartClicked;
        
        public bool IsViewHeader { get; set; }

        private void Awake()
        {
            settingsButton.onClick.AddListener(OpenSettings);
            restartButton.onClick.AddListener(OnRestart);
        }
        
        private void OnDestroy()
        {
            settingsButton.onClick.RemoveListener(OpenSettings);
            restartButton.onClick.RemoveListener(OnRestart);
        }
        
        public override  void Open()
        {
            base.Open();
            UpdatePopups();
        }

        private void UpdatePopups()
        {
            if (_queuePopups.TryDequeue(out var popup))
            {
                _currentPopup = popup;
                _currentPopup.transform.SetAsLastSibling();
                _currentPopup.Open();
                PopupOpened?.Invoke(_currentPopup);
                
                CheckOpenBehaviourPopup();
            }
            else
            {
                
            }
        }

        private void CheckOpenBehaviourPopup()
        {
            if (_currentPopup.Behaviour.IsClosedEvent)
            {
                _currentPopup.ClosePopup += OnClosePopup;
            }
            else
            {
                UpdatePopups();
            }
        }
        
        private void OnClosePopup(TypePopup typePopup)
        {
            if (_currentPopup.Behaviour.Type != typePopup) return;
            _currentPopup.ClosePopup -= OnClosePopup;
            PopupClosed?.Invoke(_currentPopup);
            
            if (_currentPopup.Behaviour.IsDestroyed)
                DestroyPopupEvent?.Invoke(typePopup);

            UpdatePopups();
        }
        
        private void OpenSettings()
        {
            SettingsClicked?.Invoke();
        }

        private void OnRestart()
        {
            RestartClicked?.Invoke();
        }
    }
}