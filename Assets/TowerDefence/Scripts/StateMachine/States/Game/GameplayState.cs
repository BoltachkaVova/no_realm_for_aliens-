using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game;
using TowerDefence.Scripts.Game.Level;
using TowerDefence.Scripts.Game.Level.Boosters;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Loop;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.UI;
using TowerDefence.Scripts.UI.Game;
using TowerDefence.Scripts.UI.Loading;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TowerDefence.Scripts.StateMachine.States.Game
{
    public class GameplayState : IState, ITickableState, ILateTickableState
    {
        private readonly StateMachine _stateMachine;
        private readonly SessionHolder _sessionHolder;
        private readonly PauseService _pauseService;
        private readonly LoadingWindow _loadingWindow;

        private bool _isPaused;
        private bool _isRestartRequested;

        private LevelController _levelController;
        private GameUI _gameUI;
        private GameLoop _loop;
        private RoundsController _rounds;
        private BoostersController _boosters;

        public GameplayState(StateMachine stateMachine,
            SessionHolder sessionHolder,
            PauseService pauseService, 
            LoadingWindow loadingWindow)
        {
            _stateMachine = stateMachine;
            _sessionHolder = sessionHolder;
            _pauseService = pauseService;
            _loadingWindow = loadingWindow;
        }

        public UniTask Enter()
        {
            var session = _sessionHolder.Get<GameSession>();
            _levelController = session.LevelController;
            _loop = session.Loop;
            _rounds = session.Rounds;
            _boosters = session.Boosters;

            _gameUI = session.GameUI;
            _isRestartRequested = false;
            _gameUI.RestartConfirmed += OnRestartConfirmed;

            _isPaused = _pauseService.IsPaused;
            _pauseService.PauseChanged += OnPausedGame;

            _levelController.WinLevel += OnWin;
            _levelController.LoseLevel += OnLose;
            return UniTask.CompletedTask;
        }


        public void Tick()
        {
#if UNITY_EDITOR
            if (Keyboard.current.bKey.wasPressedThisFrame) _boosters?.Complete();
#endif
            if (_isPaused || _isRestartRequested) return;
#if UNITY_EDITOR
            if (Keyboard.current.wKey.wasPressedThisFrame) OnWin();
            if (Keyboard.current.lKey.wasPressedThisFrame) OnLose();

            if (Keyboard.current.rKey.wasPressedThisFrame)
                _stateMachine.Enter<LoadGameSceneState>();

            if (Keyboard.current.sKey.wasPressedThisFrame) _levelController.StartRound();
            if (Keyboard.current.fKey.wasPressedThisFrame) _rounds?.FinishRound();
#endif
            _loop?.Tick(Time.deltaTime);
        }

        public void LateTick()
        {
            if (_isPaused || _isRestartRequested) return;
            _loop?.LateTick(Time.deltaTime);
        }

        public UniTask Exit()
        {
            _levelController.WinLevel -= OnWin;
            _levelController.LoseLevel -= OnLose;

            _pauseService.PauseChanged -= OnPausedGame;
            _gameUI.RestartConfirmed -= OnRestartConfirmed;

            _levelController = null;
            _gameUI = null;
            _loop = null;
            _rounds = null;
            _boosters = null;
            return UniTask.CompletedTask;
        }


        private void OnPausedGame(bool isOn) => _isPaused = isOn;

        private void OnWin()
        {
            if (_isRestartRequested) return;
            _stateMachine.Enter<ResultState, bool>(true);
        }

        private void OnLose()
        {
            if (_isRestartRequested) return;
            _stateMachine.Enter<ResultState, bool>(false);
        }

        private void OnRestartConfirmed()
        {
            if (_isRestartRequested)
                return;

            RestartLevelAsync().Forget();
        }

        private async UniTask RestartLevelAsync()
        {
            _isRestartRequested = true;
            try
            {
                _loadingWindow.Loading();
               // todo remove one hp
                await _levelController.RestartLevel();
                await _loadingWindow.Complete();
            }
            finally
            {
                _isRestartRequested = false;
            }
        }
    }
}