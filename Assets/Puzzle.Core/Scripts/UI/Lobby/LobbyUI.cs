using System;
using Puzzle.Core.Scripts.Lobby;
using Puzzle.Core.Scripts.Services.Audio;
using Puzzle.Core.Scripts.Services.Haptics;
using Puzzle.Core.Scripts.UI.Game.Popups;

namespace Puzzle.Core.Scripts.UI.Lobby
{
    public class LobbyUI
    {
        private readonly IAudioService _audioService;
        private readonly IHapticsService _hapticsService;
        
        private LobbyWindow _lobbyWindow;
        private SettingsPopup _settingsPopup;

        public event Action PlayClicked;
        
        public LobbyUI(IAudioService audioService,
            IHapticsService hapticsService)
        {
            _audioService = audioService;
            _hapticsService = hapticsService;
        }
        public void Bind(LobbySceneContext sceneContext)
        {
            _lobbyWindow = sceneContext.LobbyWindow;
            _settingsPopup = sceneContext.SettingsPopup;

            _lobbyWindow.PlayClicked += OnPlay;
        }
        
        public void Unbind()
        {
            _lobbyWindow.PlayClicked -= OnPlay;
            _settingsPopup = null;
            _lobbyWindow = null;
        }
        
        private void OnPlay()
        {
            PlayClicked?.Invoke();
        }

        public void Show()
        {
            _lobbyWindow.Open();
        }
    }
}