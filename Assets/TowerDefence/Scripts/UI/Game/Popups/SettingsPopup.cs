using System;
using TowerDefence.Scripts.Services.Audio;
using TowerDefence.Scripts.Services.Haptics;
using TowerDefence.Scripts.UI.Base.Popup;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Game.Popups
{
    public class SettingsPopup : BasePopup
    {
        [SerializeField] private Button hapticsButton;
        [SerializeField] private Button soundButton;
        [SerializeField] private Button musicButton;
        
        private IAudioService _audioService;
        private IHapticsService _hapticsService;
        public override void Construct(params object[] objects) { }
        
        public void Setup(IAudioService audioService, 
            IHapticsService hapticsService)
        {
            if(_audioService != null) return;
            _audioService = audioService;
            _hapticsService = hapticsService;
            
            hapticsButton.image.color = _hapticsService.IsOn ?
                Color.green : Color.red;
            
            soundButton.image.color = _audioService.IsSoundOn ?
                Color.green : Color.red;
            
            musicButton.image.color = _audioService.IsMusicOn ?
                Color.green : Color.red;
        }

        protected override void Awake()
        {
            base.Awake();
            hapticsButton.onClick.AddListener(OnHapticsButtonClicked);
            soundButton.onClick.AddListener(OnSoundButtonClicked);
            musicButton.onClick.AddListener(OnMusicButtonClicked);
        }

        private void OnDestroy()
        {
            hapticsButton.onClick.RemoveListener(OnHapticsButtonClicked);
            soundButton.onClick.RemoveListener(OnSoundButtonClicked);
            musicButton.onClick.RemoveListener(OnMusicButtonClicked);
        }

        private void OnMusicButtonClicked()
        {
            _audioService.ToggleMusic();
            musicButton.image.color = _audioService.IsMusicOn ?
                Color.green : Color.red;
        }

        private void OnSoundButtonClicked()
        {
            _audioService.ToggleSound();
            soundButton.image.color = _audioService.IsSoundOn ?
                Color.green : Color.red;
        }

        private void OnHapticsButtonClicked()
        {
            _hapticsService.Toggle();
            hapticsButton.image.color = _hapticsService.IsOn ?
                Color.green : Color.red;
        }

       
    }
}