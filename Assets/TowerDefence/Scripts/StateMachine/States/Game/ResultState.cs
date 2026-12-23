using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.Services.Audio;
using TowerDefence.Scripts.Services.Configs;
using TowerDefence.Scripts.Services.Haptics;
using TowerDefence.Scripts.Services.SaveSystem;
using TowerDefence.Scripts.StateMachine.Flows;
using TowerDefence.Scripts.UI.Game.Result;
using TowerDefence.Scripts.UI.Loading;

namespace TowerDefence.Scripts.StateMachine.States.Game
{
    public class ResultState : IPayloadState<bool>
    {
        private readonly IGameFlow _gameFlow;
        private readonly IAudioService _audio;
        private readonly IHapticsService _haptics;
        private readonly SessionHolder _sessionHolder;
        private readonly ISaveSystem _saveSystem;
        private readonly LevelProgress _levelProgress;
        private readonly StateMachine _stateMachine;
        private readonly LoadingWindow _loadingWindow;

        public ResultState(IGameFlow gameFlow,
            IAudioService audio,
            IHapticsService haptics,
            SessionHolder sessionHolder,
            ISaveSystem saveSystem,
            LevelProgress levelProgress,
            StateMachine stateMachine,
            LoadingWindow loadingWindow)
        {
            _gameFlow = gameFlow;
            _audio = audio;
            _haptics = haptics;
            _sessionHolder = sessionHolder;

            _saveSystem = saveSystem;
            _levelProgress = levelProgress;
            _stateMachine = stateMachine;
            _loadingWindow = loadingWindow;
        }

        public async UniTask Enter(bool isWin)
        {
            _audio.PlaySound(isWin ? TypeSound.Win : TypeSound.Lose);
            _haptics.Play(isWin ? HapticType.Success : HapticType.Failure);

            var session = _sessionHolder.Get<GameSession>();
            var levelNumber = _saveSystem.GetData.ProgressLevels.NormalLevel;

            if (isWin)
                _levelProgress.CompleteLevel();

            var action = await session.GameUI.ShowResult(
                isWin, levelNumber, _gameFlow.IsLobbyAvailable);

            if (action == TypeResultAction.GoToLobby 
                && _gameFlow.IsLobbyAvailable)
            {
                _gameFlow.HomePressed();
                return;
            }

            if (isWin)
            {
                _stateMachine.Enter<LoadLevelState>();
                return;
            }

            _loadingWindow.Loading();

            try
            {
                await session.LevelController.RestartLevel();
                session.GameUI.ReopenGameWindow();
            }
            finally
            {
                await _loadingWindow.Complete(0.15f);
            }

            _stateMachine.Enter<GameplayState>();
        }

        public UniTask Exit()
        {
            return UniTask.CompletedTask;
        }
    }
}