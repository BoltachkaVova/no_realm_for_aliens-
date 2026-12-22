using Puzzle.Core.Scripts.Configs;
using Puzzle.Core.Scripts.Services.SaveSystem;
using Puzzle.Core.Scripts.StateMachine.States.Game;
using Puzzle.Core.Scripts.StateMachine.States.Lobby;

namespace Puzzle.Core.Scripts.StateMachine.Flows
{
    public class GameFlow : IGameFlow
    {
        private readonly StateMachine _stateMachine;
        private readonly GameFlowConfig _gameFlowConfig;
        private readonly ISaveSystem _saveSystem;

        public bool IsLobbyAvailable =>
            _gameFlowConfig.HasLobby &&
            _saveSystem.GetData.ProgressLevels.NormalLevel
            >= _gameFlowConfig.LobbyFromLevel;

        public GameFlow(StateMachine stateMachine,
            GameFlowConfig gameFlowConfig,
            ISaveSystem saveSystem)
        {
            _stateMachine = stateMachine;
            _gameFlowConfig = gameFlowConfig;
            _saveSystem = saveSystem;
        }

        public void AfterBoot()
        {
            if (IsLobbyAvailable)
            {
                GoToLobby();
            }
            else
            {
                _stateMachine.Enter<LoadGameSceneState>();
            }
        }

        public void PlayPressed()
        {
            _stateMachine.Enter<LoadGameSceneState>();
        }

        public void HomePressed()
        {
            if (IsLobbyAvailable)
            {
                GoToLobby();
            }
        }

        private void GoToLobby()
        {
            _stateMachine.Enter<LoadLobbySceneState>();
        }
    }
}