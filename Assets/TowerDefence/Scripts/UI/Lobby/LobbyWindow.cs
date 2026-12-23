using System;
using TowerDefence.Scripts.UI.Base.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Lobby
{
    public class LobbyWindow : BaseWindow
    {
        [SerializeField] private Button playButton;

        public event Action PlayClicked;
        private void Awake()
        {
            playButton.onClick.AddListener(OnPlay);
        }


        private void OnDestroy()
        {
            playButton.onClick.RemoveListener(OnPlay);
        }

        private void OnPlay()
        {
            PlayClicked?.Invoke();
        }
    }
}