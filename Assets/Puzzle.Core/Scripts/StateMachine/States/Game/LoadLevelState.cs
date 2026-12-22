using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Game;
using Puzzle.Core.Scripts.Services;
using Puzzle.Core.Scripts.Services.Loaders;
using Puzzle.Core.Scripts.Services.SaveSystem;
using Puzzle.Core.Scripts.UI.Loading;
using UnityEngine;

namespace Puzzle.Core.Scripts.StateMachine.States.Game
{
    public class LoadLevelState : IState
    {
        private readonly LevelLoader _levelLoader;
        private readonly LoadingWindow _loading;
        private readonly StateMachine _stateMachine;
        private readonly ISaveSystem _saveSystem;
        private readonly PauseService _pauseService;
        private readonly SessionHolder _sessionHolder;
        private readonly LevelProgress _levelProgress;

        public LoadLevelState(LevelLoader levelLoader,
            LoadingWindow loading,
            StateMachine stateMachine,
            ISaveSystem saveSystem,
            PauseService pauseService,
            SessionHolder sessionHolder,
            LevelProgress levelProgress)
        {
            _levelLoader = levelLoader;
            _loading = loading;
            _stateMachine = stateMachine;
            _saveSystem = saveSystem;
            _pauseService = pauseService;
            _sessionHolder = sessionHolder;
            _levelProgress = levelProgress;
        }

        public async UniTask Enter()
        {
            var session = _sessionHolder.Get<GameSession>();
            _loading.Loading();

            try
            {
                _pauseService.Reset();

                var levelId = await _levelProgress.GetCurrentLevelID();
                var levelData = await _levelLoader.Load(levelId);

                await session.LevelController.SetupLevel(levelData);
                await session.GameUI.ShowGame(_saveSystem.GetData.ProgressLevels);
            }
            finally
            {
                await _loading.Complete(0.15f);
            }

            _stateMachine.Enter<GameplayState>();
        }

        public UniTask Exit()
        {
            return UniTask.CompletedTask;
        }
    }
}