using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs.Levels;
using TowerDefence.Scripts.Game.Level.Altars;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Boosters;
using TowerDefence.Scripts.Game.Level.Enemies;
using TowerDefence.Scripts.Game.Level.Experience;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Heroes;
using TowerDefence.Scripts.Game.Level.Projectiles;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Level.Statues;
using TowerDefence.Scripts.Game.Level.Waves;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level
{
    public class LevelController
    {
        private readonly Builder.Builder _builder;
        private readonly GridController _gridController;
        private readonly AltarsController _altarsController;
        private readonly StatuesController _statuesController;
        private readonly RoundsController _rounds;
        private readonly HeroesController _heroesController;
        private readonly EnemiesController _enemiesController;
        private readonly WavesController _wavesController;
        private readonly BattleGrid _battleGrid;
        private readonly ProjectilesController _projectiles;
        private readonly ExperienceController _experience;
        private readonly BoostersController _boosters;
        private readonly Transform _levelRoot;

        private LevelConfig _levelConfig;
        private BaseLevelView _levelView;

        private bool _isLoading;
        private bool _isFinished;
        private bool _disposed;

        public event Action LoseLevel;
        public event Action WinLevel;

        public LevelController(
            Builder.Builder builder,
            GridController gridController,
            AltarsController altarsController,
            StatuesController statuesController,
            RoundsController rounds,
            HeroesController heroesController,
            EnemiesController enemiesController,
            WavesController wavesController,
            BattleGrid battleGrid,
            ProjectilesController projectiles,
            ExperienceController experience,
            BoostersController boosters,
            Transform levelRoot)
        {
            _builder = builder;
            _gridController = gridController;
            _altarsController = altarsController;
            _statuesController = statuesController;
            _rounds = rounds;
            _heroesController = heroesController;
            _enemiesController = enemiesController;
            _wavesController = wavesController;
            _battleGrid = battleGrid;
            _projectiles = projectiles;
            _experience = experience;
            _boosters = boosters;
            _levelRoot = levelRoot;

            _statuesController.StatuesLost += CheckLose;
            _heroesController.HeroesLost += CheckLose;
            _rounds.RoundFinished += OnRoundFinished;
        }

        public void StartRound()
        {
            if (_isFinished || _isLoading) return;
            if (!_statuesController.HasStatues) return;

            _rounds.StartRound();
        }

        private void OnRoundFinished(int round)
        {
            if (_isFinished) return;

            if (round < _levelConfig.Rounds.Length)
            {
                _projectiles.Clear();
                return;
            }

            _isFinished = true;
            _projectiles.Stop();
            _boosters.Reset();
            WinLevel?.Invoke();
        }

        private void CheckLose()
        {
            if (_isFinished || !_rounds.IsRunning) return;
            if (_statuesController.HasStatues ||
                _heroesController.HasHeroes) return;

            _isFinished = true;
            _projectiles.Stop();
            _boosters.Reset();
            LoseLevel?.Invoke();
        }

        public async UniTask SetupLevel(LevelConfig levelConfig)
        {
            ThrowIfDisposed();

            if (_isLoading)
                throw new InvalidOperationException("Level is already loading.");

            if (levelConfig == null)
                throw new ArgumentNullException(nameof(levelConfig));

            _isLoading = true;

            try
            {
                ClearLevel();

                _levelConfig = levelConfig;

                _levelView = await _builder.CreateLevelView(
                    _levelConfig.ViewSettings,
                    _levelRoot);

                ThrowIfDisposed();

                await SetupGrid();

                ThrowIfDisposed();

                await _levelView.Initialize();

                ThrowIfDisposed();

                Debug.Log($"Level {_levelConfig.name} setup complete.");
            }
            catch
            {
                ClearLevel();
                throw;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async UniTask SetupGrid()
        {
            _statuesController.Clear();
            _heroesController.Clear();
            _enemiesController.Clear();
            _projectiles.Clear();
            _rounds.Reset();
            _isFinished = false;

            if (_levelView.CellsRoot == null)
                throw new InvalidOperationException(
                    $"CellsRoot is missing in {_levelView.name}");

            await _gridController.SetupGrid(
                _levelConfig.GridSettings,
                _levelConfig.ViewSettings.cellsViewSettings,
                _levelView.CellsRoot);

            var enemySpawnX = _gridController.EnemySpawnX;

            _battleGrid.Setup(_levelConfig.BattleField,
                _gridController.Left, enemySpawnX + 2f,
                enemySpawnX - 1f);


            _levelView.SetBattleGrid(_battleGrid);
            _wavesController.Setup(_levelConfig.Rounds);
            _boosters.Reset();
            _experience.Setup(_levelConfig.ExperienceLevels);
            
            _altarsController.RecalculateEnergy();
        }

        public async UniTask RestartLevel()
        {
            ThrowIfDisposed();

            if (_isLoading)
                throw new InvalidOperationException("Level is already loading.");

            if (_levelView == null || _levelConfig == null)
                throw new InvalidOperationException("Level is not initialized.");

            _isLoading = true;

            try
            {
                await SetupGrid();
                ThrowIfDisposed();
                await _levelView.ResetView();
                ThrowIfDisposed();

                Debug.Log("Level restart complete.");
            }
            catch
            {
                ClearLevel();
                throw;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void ClearLevel()
        {
            _statuesController.Clear();
            _heroesController.Clear();
            _gridController.Clear();
            _enemiesController.Clear();
            _projectiles.Clear();

            if (_levelView != null)
                _builder.ReleaseLevelView(_levelView);

            _levelView = null;
            _levelConfig = null;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            if (!_isLoading)
                ClearLevel();
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(LevelController));
        }
    }
}