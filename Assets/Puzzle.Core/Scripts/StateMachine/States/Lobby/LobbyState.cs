using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Lobby;
using Puzzle.Core.Scripts.Services;
using Puzzle.Core.Scripts.StateMachine.Flows;
using Puzzle.Core.Scripts.UI.Lobby;

namespace Puzzle.Core.Scripts.StateMachine.States.Lobby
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