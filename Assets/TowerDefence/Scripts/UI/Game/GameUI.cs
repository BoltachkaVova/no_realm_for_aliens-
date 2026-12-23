using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Data.App;
using TowerDefence.Scripts.Game;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.Services.Audio;
using TowerDefence.Scripts.Services.Haptics;
using TowerDefence.Scripts.Services.Loaders;
using TowerDefence.Scripts.UI.Base.Popup;
using TowerDefence.Scripts.UI.Configs;
using TowerDefence.Scripts.UI.Game.Popups;
using TowerDefence.Scripts.UI.Game.Result;
using UnityEngine;

namespace TowerDefence.Scripts.UI.Game
{
    public class GameUI
    {
        private readonly PopupsLoader _popupsLoader;
        private readonly IAudioService _audioService;
        private readonly IHapticsService _hapticsService;
        private readonly PopupScenariosConfig _popupScenariosConfig;
        private readonly PauseService _pauseService;

        private GameWindow _gameWindow;
        private ResultWindow _resultWindow;

        private SettingsPopup _settingsPopup;
        private RestartLevelConfirmPopup _restartPopup;

        private bool _isRestartPopupLoading;

        public event Action RestartConfirmed;

        public GameUI(PopupsLoader popupsLoader,
            IAudioService audioService,
            IHapticsService hapticsService,
            PopupScenariosConfig popupScenariosConfig,
            PauseService pauseService)
        {
            _popupsLoader = popupsLoader;
            _audioService = audioService;
            _hapticsService = hapticsService;
            _popupScenariosConfig = popupScenariosConfig;
            _pauseService = pauseService;
        }

        public void Bind(GameSceneContext context)
        {
            _gameWindow = context.GameWindow;
            _resultWindow = context.ResultWindow;
            _settingsPopup = context.SettingsPopup;

            _gameWindow.DestroyPopupEvent += _popupsLoader.ReleasePopup;
            _resultWindow.DestroyPopupEvent += _popupsLoader.ReleasePopup;

            _settingsPopup.Setup(_audioService, _hapticsService);
            _settingsPopup.ClosePopup += OnClosedSettings;

            _gameWindow.SettingsClicked += OnOpenSettings;
            _gameWindow.PopupOpened += OnOpenPopup;
            _gameWindow.PopupClosed += OnClosePopup;
            _gameWindow.RestartClicked += OnRestartClicked;
        }


        public void Unbind()
        {
            if (_gameWindow == null) return;
            ReleaseRestartPopup();

            _gameWindow.DestroyPopupEvent -= _popupsLoader.ReleasePopup;
            _resultWindow.DestroyPopupEvent -= _popupsLoader.ReleasePopup;
            
            _settingsPopup.ClosePopup -= OnClosedSettings;
            _gameWindow.SettingsClicked -= OnOpenSettings;
            _gameWindow.PopupOpened -= OnOpenPopup;
            _gameWindow.PopupClosed -= OnClosePopup;
            _gameWindow.RestartClicked -= OnRestartClicked;
            
            _gameWindow = null;
            _resultWindow = null;
            _settingsPopup = null;
        }


        public async UniTask ShowGame(ProgressLevelsData progressLevels)
        {
            foreach (var type in _popupScenariosConfig.GetPopups(progressLevels.NormalLevelID))
            {
                var popup = await _popupsLoader.GetPopup<BasePopup>
                    (type, _gameWindow.transform);

                popup.Construct(progressLevels);
                _gameWindow.EnqueuePopup(popup);
            }

            _gameWindow.Open();
        }
        
        public void ReopenGameWindow()
        {
            _gameWindow.Open();
        }

        public async UniTask<TypeResultAction> ShowResult(bool isWin, 
            int level, bool canGoToLobby)
        {
            var type = isWin ? TypePopup.Win : TypePopup.Lose;
            var window = _resultWindow;
            var popup = await _popupsLoader.GetPopup<ResultPopup>(
                type, window.transform);

            popup.Construct(level);
            popup.Prepare(canGoToLobby);

            _gameWindow.Close();

            var closed = new UniTaskCompletionSource<TypeResultAction>();
            void OnClose() => closed.TrySetResult(popup.SelectedAction);

            window.CloseEvent += OnClose;

            try
            {
                window.EnqueuePopup(popup);
                window.Open();
                return await closed.Task;
            }
            finally
            {
                window.CloseEvent -= OnClose;
            }
        }

        private void OnRestartClicked()
        {
            ShowRestartPopup().Forget();
        }

        private void OnOpenSettings()
        {
            if (!_settingsPopup.IsClosed) return;
            _settingsPopup.Open();
            _pauseService.Pause();
        }

        private void OnClosedSettings(TypePopup _)
        {
            _pauseService.Resume();
        }

        private void OnClosePopup(BasePopup popup)
        {
            if (popup.Behaviour.IsPausedGame)
                _pauseService.Resume();
        }

        private void OnOpenPopup(BasePopup popup)
        {
            if (popup.Behaviour.IsPausedGame)
                _pauseService.Pause();
        }

        private async UniTask ShowRestartPopup()
        {
            if (_gameWindow == null || _isRestartPopupLoading || _restartPopup != null)
                return;

            var gameWindow = _gameWindow;
            _isRestartPopupLoading = true;

            try
            {
                var popup = await _popupsLoader.GetPopup<RestartLevelConfirmPopup>(
                    TypePopup.RestartLevelConfirmPopup,
                    gameWindow.transform);

                if (popup == null || gameWindow == null ||
                    _gameWindow != gameWindow || !gameWindow.gameObject.activeInHierarchy)
                    return;

                _restartPopup = popup;
                popup.Confirmed += OnRestartConfirmed;
                popup.ClosePopup += OnRestartPopupClosed;

                _pauseService.Pause();
                popup.transform.SetAsLastSibling();
                popup.Open();
            }
            catch (Exception exception)
            {
                ReleaseRestartPopup();
                Debug.LogException(exception);
            }
            finally
            {
                _isRestartPopupLoading = false;
            }
        }

        private void OnRestartConfirmed()
        {
            RestartConfirmed?.Invoke();
        }

        private void OnRestartPopupClosed(TypePopup _)
        {
            ReleaseRestartPopup();
        }

        private void ReleaseRestartPopup()
        {
            if (_restartPopup == null)
                return;

            _restartPopup.Confirmed -= OnRestartConfirmed;
            _restartPopup.ClosePopup -= OnRestartPopupClosed;
            _restartPopup = null;

            _pauseService.Resume();
        }
    }
}
