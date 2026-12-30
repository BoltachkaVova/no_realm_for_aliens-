using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Altar;
using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Configs.Experience;
using TowerDefence.Scripts.Game.Configs.Heroes;
using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level;
using TowerDefence.Scripts.Game.Level.Altars;
using TowerDefence.Scripts.Game.Level.Boosters;
using TowerDefence.Scripts.Game.Level.Builder;
using TowerDefence.Scripts.Game.Level.Enemies;
using TowerDefence.Scripts.Game.Level.Experience;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Heroes;
using TowerDefence.Scripts.Game.Level.Projectiles;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Level.Statues;
using TowerDefence.Scripts.Game.Level.Waves;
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
        [Header("UI Elements")] [SerializeField]
        private GameWindow gameWindow;

        [SerializeField] private ResultWindow resultWindow;
        [SerializeField] private SettingsPopup settingsPopup;

        [Header("Parents")] [SerializeField] private Transform levelRoot;
        [SerializeField] private Transform poolRoot;
        [SerializeField] private Transform heroesRoot;
        [SerializeField] private Transform enemiesRoot;
        [SerializeField] private Transform projectilesRoot;

        [Header("Configs")] [SerializeField] private PrefabsConfig prefabsConfig;
        [SerializeField] private PopupScenariosConfig popupScenariosConfig;
        [SerializeField] private AddressablePopupsConfig addressablePopupsConfig;
        [SerializeField] private ExperienceConfig experienceConfig;

        [Header("Catalogs")] [SerializeField] private AltarCatalogConfig altarCatalogConfig;
        [SerializeField] private StatueCatalogConfig statueCatalogConfig;
        [SerializeField] private HeroCatalogConfig heroCatalogConfig;
        [SerializeField] private EnemyCatalogConfig enemyCatalogConfig;

        public GameWindow GameWindow => gameWindow;
        public ResultWindow ResultWindow => resultWindow;
        public SettingsPopup SettingsPopup => settingsPopup;


        public GameSession CreateGameSession(IAudioService audioService,
            IHapticsService hapticsService, PauseService pauseService)
        {
            var camera = Camera.main;
            var pool = new Pool(poolRoot);
            var gameLoop = new GameLoop();
            var cameraController = new CameraController(camera);
            var round = new RoundsController();


            var builder = new Builder(pool, prefabsConfig,
                altarCatalogConfig, statueCatalogConfig,
                heroCatalogConfig, enemyCatalogConfig);

            var projectiles = new ProjectilesController(builder, projectilesRoot);
            var grid = new GridController(builder, cameraController);
            var battleGrid = new BattleGrid();
            var altars = new AltarsController(grid);
            var heroes = new HeroesController(builder, battleGrid, round,
                projectiles, heroesRoot);

            var input = new InputController(camera, grid);

            var statues = new StatuesController(builder, round, heroes, battleGrid);
            var enemies = new EnemiesController(builder, grid, battleGrid, projectiles, enemiesRoot);
            var wave = new WavesController(round, enemies);

            var experience = new ExperienceController(experienceConfig, enemies);

            var boosters = new BoostersController(experience, pauseService);

            var level = new LevelController(builder, grid, altars,
                statues, round, heroes, enemies, wave, battleGrid,
                projectiles, experience, boosters,
                levelRoot);

            var cellInteraction = new CellInteraction(input, statues);

            var popupsLoader = new PopupsLoader(addressablePopupsConfig);
            var ui = new GameUI(popupsLoader, audioService,
                hapticsService, popupScenariosConfig, pauseService);

            gameLoop.Add(input);
            gameLoop.Add(statues);
            gameLoop.Add(heroes);
            gameLoop.Add(enemies);
            gameLoop.Add(projectiles);
            gameLoop.Add(wave);

            ui.Bind(this);

            return new GameSession(level, ui, pool,
                popupsLoader, gameLoop, cellInteraction, round, boosters);
        }
    }
}