using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Levels;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.Services.Audio;
using TowerDefence.Scripts.Services.Configs;
using TowerDefence.Scripts.Services.Haptics;
using TowerDefence.Scripts.Services.Loaders;
using TowerDefence.Scripts.Services.Network;
using TowerDefence.Scripts.Services.SaveSystem;
using TowerDefence.Scripts.StateMachine.Configs;
using TowerDefence.Scripts.StateMachine.Flows;
using TowerDefence.Scripts.StateMachine.States.Bootstrap;
using TowerDefence.Scripts.StateMachine.States.Game;
using TowerDefence.Scripts.StateMachine.States.Lobby;
using TowerDefence.Scripts.StateMachine.Tasks;
using TowerDefence.Scripts.UI.Loading;
using UnityEngine;

namespace TowerDefence.Scripts
{
    public class AppRoot : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource soundsSource;
        [SerializeField] private LoadingWindow loadingWindow;

        [Header("Configs")] 
        [SerializeField] private AudioConfig audioConfig;
        [SerializeField] private GameFlowConfig gameFlowConfig;
        [SerializeField] private LevelsCatalogConfig levelsCatalogConfig;

        private StateMachine.StateMachine _stateMachine;
        private InternetConnectionService _internetConnection;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SetupAppSettings();
            
            _stateMachine = new StateMachine.StateMachine();
            _stateMachine.StateChanged += state => Debug.Log($"[FSM] → {state.GetType().Name}");

            var saveSystem = new SaveSystemPlayerPrefs();
            var sceneLoader = new ScenesLoader();
            var levelLoader = new LevelLoader(levelsCatalogConfig);
            var gameFlow = new GameFlow(_stateMachine, gameFlowConfig, saveSystem);

            var audioService = new AudioService(saveSystem, audioConfig,
                musicSource, soundsSource);
            var hapticsService = new HapticsService(saveSystem);
            var pauseService = new PauseService();

            var sessionHolder = new SessionHolder();
            var levelProgress = new LevelProgress(saveSystem, levelsCatalogConfig.Count);

            _stateMachine.Register(new BootstrapState(gameFlow, loadingWindow,
                new SaveLoadTask(saveSystem),
                new AudioLoadTask(audioService))); // todo register tasks


            _stateMachine.Register(new LoadLobbySceneState(sessionHolder, pauseService,
                loadingWindow, sceneLoader, audioService, hapticsService, _stateMachine));
            _stateMachine.Register(new LobbyState(sessionHolder, gameFlow));


            _stateMachine.Register(new LoadGameSceneState(sceneLoader, _stateMachine,
                sessionHolder, audioService, hapticsService, pauseService, loadingWindow));
            _stateMachine.Register(new LoadLevelState(levelLoader,
                loadingWindow, _stateMachine, saveSystem, pauseService,
                sessionHolder, levelProgress));
            _stateMachine.Register(new GameplayState(_stateMachine,
                sessionHolder, pauseService, loadingWindow));
            _stateMachine.Register(new ResultState(gameFlow, audioService,
                hapticsService, sessionHolder, saveSystem, levelProgress, _stateMachine, loadingWindow));
        }
        
        private void Start()
        {
            SetupInternetConnection();
            _stateMachine.Enter<BootstrapState>();
        }

        private void Update()
        {
            _stateMachine?.Tick();
        }

        private void LateUpdate()
        {
            _stateMachine?.LateTick();
        }

        private void SetupInternetConnection()
        {
            var url = "https://connectivitycheck.gstatic.com/generate_204";
            _internetConnection = new InternetConnectionService(url,
                TimeSpan.FromSeconds(15));

            _internetConnection.StatusChanged += status =>
                Debug.Log($"[Internet] {status}");

            _internetConnection.MonitorAsync(destroyCancellationToken).Forget();
        }

        private void SetupAppSettings()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }
    }
}