using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Lobby;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.StateMachine.Flows;
using TowerDefence.Scripts.UI.Lobby;

namespace TowerDefence.Scripts.StateMachine.States.Lobby
{
    public class LobbyState : IState
    {
        private readonly SessionHolder _sessionHolder;
        private readonly IGameFlow _gameFlow;

        private LobbyUI _lobbyUI;

        public LobbyState(SessionHolder sessionHolder,
            IGameFlow gameFlow)
        {
            _sessionHolder = sessionHolder;
            _gameFlow = gameFlow;
        }

        public UniTask Enter()
        {
            _lobbyUI = _sessionHolder.Get<LobbySession>().LobbyUI;
            _lobbyUI.PlayClicked += OnPlayGame;
            _lobbyUI.Show();
            
            return UniTask.CompletedTask;
        }
        
        public UniTask Exit()
        {
            _lobbyUI.PlayClicked-= OnPlayGame;
            _lobbyUI = null;
            return UniTask.CompletedTask;
        }
        
        private void OnPlayGame()
        {
            _gameFlow.PlayPressed();
        }
    }
}