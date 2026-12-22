using Puzzle.Core.Scripts.Configs;
using Puzzle.Core.Scripts.Game.Level;
using Puzzle.Core.Scripts.Game.Level.Builder;
using Puzzle.Core.Scripts.Services;
using Puzzle.Core.Scripts.Services.Audio;
using Puzzle.Core.Scripts.Services.Haptics;
using Puzzle.Core.Scripts.Services.Loaders;
using Puzzle.Core.Scripts.UI.Game;
using Puzzle.Core.Scripts.UI.Game.Popups;
using Puzzle.Core.Scripts.UI.Game.Result;
using UnityEngine;

namespace Puzzle.Core.Scripts.Game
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

        [Header("Configs")] [SerializeField] private PrefabsConfig prefabsConfig;
        [SerializeField] private ColorsConfig colorsConfig;
        [SerializeField] private BuilderConfig builderConfig;
        [SerializeField] private PopupScenariosConfig popupScenariosConfig;
        [SerializeField] private AddressablePopupsConfig addressablePopupsConfig;

        public GameWindow GameWindow => gameWindow;
        public ResultWindow ResultWindow => resultWindow;
        public SettingsPopup SettingsPopup => settingsPopup;


        public GameSession CreateGameSession(IAudioService audioService,
            IHapticsService hapticsService, PauseService pauseService)
        {
            var pool = new Pool(prefabsConfig, poolRoot);
            var builder = new Builder(pool, colorsConfig, builderConfig);
            var level = new LevelController(builder, levelRoot);

            var popupsLoader = new PopupsLoader(addressablePopupsConfig);
            var ui = new GameUI(popupsLoader, audioService,
                hapticsService, popupScenariosConfig, pauseService);
            ui.Bind(this);

            return new GameSession(level, ui, pool, popupsLoader);
        }
    }
}