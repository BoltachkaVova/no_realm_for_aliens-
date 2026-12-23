using TowerDefence.Scripts.Services.SaveSystem;
using TowerDefence.Scripts.StateMachine.Configs;
using TowerDefence.Scripts.StateMachine.States.Game;
using TowerDefence.Scripts.StateMachine.States.Lobby;

namespace TowerDefence.Scripts.StateMachine.Flows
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