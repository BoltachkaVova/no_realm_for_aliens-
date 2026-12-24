using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Altar;
using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level;
using TowerDefence.Scripts.Game.Level.Altars;
using TowerDefence.Scripts.Game.Level.Builder;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Level.Statues;
using TowerDefence.Scripts.Game.Loop;
using TowerDefence.Scripts.Services;
using TowerDefence.Scripts.Services.Audio;
using TowerDefence.Scripts.Services.Haptics;
using TowerDefence.Scripts.Services.Loaders;
using TowerDefence.Scripts.UI.Configs;
using TowerDefence.Scripts.UI.Game;
using TowerDefence.Scripts.UI.Game.Popups;
using TowerDefence.Scripts.UI.Game.Result;
using UnityEngine;

namespace TowerDefence.Scripts.Game
{
    public class GameSceneContext : MonoBehaviour
    {
        [Header("UI Elements")] 
        [SerializeField] private GameWindow gameWindow;
        [SerializeField] private ResultWindow resultWindow;
        [SerializeField] private SettingsPopup settingsPopup;

        [Header("Parents")] 
        [SerializeField] private Transform levelRoot;
        [SerializeField] private Transform poolRoot;

        [Header("Configs")] 
        [SerializeField] private PrefabsConfig prefabsConfig;
        [SerializeField] private BuilderConfig builderConfig;
        [SerializeField] private PopupScenariosConfig popupScenariosConfig;
        [SerializeField] private AddressablePopupsConfig addressablePopupsConfig;

        [Header("Catalogs")] 
        [SerializeField] private AltarCatalogConfig altarCatalogConfig;
        [SerializeField] private StatueCatalogConfig statueCatalogConfig;

        public GameWindow GameWindow => gameWindow;
        public ResultWindow ResultWindow => resultWindow;
        public SettingsPopup SettingsPopup => settingsPopup;


        public GameSession CreateGameSession(IAudioService audioService,
            IHapticsService hapticsService, PauseService pauseService)
        {
            var camera = Camera.main;
            var pool = new Pool(poolRoot);
            var gameLoop = new GameLoop();

            var builder = new Builder(pool, prefabsConfig, builderConfig, 
                gameLoop, altarCatalogConfig, statueCatalogConfig);
            var cameraController = new CameraController(camera);


            var grid = new GridController(builder, cameraController);
            var altars = new AltarsController(grid);
            var round = new RoundsController();
            var statues = new StatuesController(builder, round);
            
            var level = new LevelController(builder, grid, altars, statues, round, levelRoot);

            var input = new InputController(camera, grid);
            var cellInteraction = new CellInteraction(input, statues);

            var popupsLoader = new PopupsLoader(addressablePopupsConfig);
            var ui = new GameUI(popupsLoader, audioService,
                hapticsService, popupScenariosConfig, pauseService);


            gameLoop.Add(input);
            gameLoop.Add(statues);
            
            ui.Bind(this);

            return new GameSession(level, ui, pool,
                popupsLoader, gameLoop, cellInteraction, round);
        }
    }
}