using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Game;
using Puzzle.Core.Scripts.Services;
using Puzzle.Core.Scripts.Services.Audio;
using Puzzle.Core.Scripts.Services.Haptics;
using Puzzle.Core.Scripts.Services.Loaders;
using Puzzle.Core.Scripts.UI.Loading;

namespace Puzzle.Core.Scripts.StateMachine.States.Game
{
    public class LoadGameSceneState : IState
    {
        private readonly ScenesLoader _loader;
        private readonly StateMachine _stateMachine;
        private readonly SessionHolder _sessionHolder;
        private readonly IAudioService _audioService;
        private readonly IHapticsService _hapticsService;
        private readonly PauseService _pauseService;
        private readonly LoadingWindow _loadingWindow;

        public LoadGameSceneState(ScenesLoader loader,
            StateMachine stateMachine, 
            SessionHolder sessionHolder,
            IAudioService audioService, 
            IHapticsService hapticsService, 
            PauseService pauseService, 
            LoadingWindow loadingWindow)
        {
            _loader = loader;
            _stateMachine = stateMachine;
            _sessionHolder = sessionHolder;
            _audioService = audioService;
            _hapticsService = hapticsService;
            _pauseService = pauseService;
            _loadingWindow = loadingWindow;
        }
        
        public async UniTask Enter()
        {
            _sessionHolder.Clear();
            _loadingWindow.Loading();
            
            var scene = await _loader.LoadScene(TypeScene.Game);
            var context = scene.FindInScene<GameSceneContext>();
            
            _sessionHolder.Set(context.CreateGameSession(_audioService, 
                _hapticsService, _pauseService));
            
            _stateMachine.Enter<LoadLevelState>();
        }
        
        public UniTask Exit()
        {
            return UniTask.CompletedTask;
        }
    }
}