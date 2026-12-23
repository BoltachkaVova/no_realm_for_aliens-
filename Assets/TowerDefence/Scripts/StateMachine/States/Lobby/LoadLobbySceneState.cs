using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Lobby;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.Services.Audio;
using TowerDefence.Scripts.Services.Haptics;
using TowerDefence.Scripts.Services.Loaders;
using TowerDefence.Scripts.UI.Loading;
using TowerDefence.Scripts.UI.Lobby;

namespace TowerDefence.Scripts.StateMachine.States.Lobby
{
    public class LoadLobbySceneState : IState
    {
        private readonly SessionHolder _sessionHolder;
        private readonly PauseService _pauseService;
        private readonly LoadingWindow _loadingWindow;
        private readonly ScenesLoader _scenesLoader;
        private readonly IAudioService _audioService;
        private readonly IHapticsService _hapticsService;
        private readonly StateMachine _stateMachine;

        public LoadLobbySceneState(SessionHolder sessionHolder,
            PauseService pauseService, LoadingWindow loadingWindow,
            ScenesLoader scenesLoader, IAudioService audioService,
            IHapticsService hapticsService, StateMachine stateMachine)
        {
            _sessionHolder = sessionHolder;
            _pauseService = pauseService;
            _loadingWindow = loadingWindow;
            _scenesLoader = scenesLoader;
            _audioService = audioService;
            _hapticsService = hapticsService;
            _stateMachine = stateMachine;
        }

        public async UniTask Enter()
        {
            _sessionHolder.Clear();
            _pauseService.Reset();
            _loadingWindow.Loading();

            var scene = await _scenesLoader.LoadScene(TypeScene.Lobby);
            var context = scene.FindInScene<LobbySceneContext>();

            var ui = new LobbyUI(_audioService, _hapticsService);
            ui.Bind(context);


            _sessionHolder.Set(new LobbySession(ui));
            await _loadingWindow.Complete();
            _stateMachine.Enter<LobbyState>();
        }

        public UniTask Exit()
        {
            return UniTask.CompletedTask;
        }
    }
}