using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Configs;
using Puzzle.Core.Scripts.Game;
using Puzzle.Core.Scripts.Services;
using Puzzle.Core.Scripts.Services.Audio;
using Puzzle.Core.Scripts.Services.Haptics;
using Puzzle.Core.Scripts.Services.SaveSystem;
using Puzzle.Core.Scripts.StateMachine.Flows;
using Puzzle.Core.Scripts.UI.Game.Result;
using Puzzle.Core.Scripts.UI.Loading;

namespace Puzzle.Core.Scripts.StateMachine.States.Game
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