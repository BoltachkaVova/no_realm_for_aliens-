using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Levels;
using TowerDefence.Scripts.Game.Level.Altars;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Level.Statues;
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
        private readonly Transform _levelRoot;

        private LevelConfig _levelConfig;
        private BaseLevelView _levelView;

        private bool _isLoading;
        private bool _disposed;

        public event Action LoseLevel;
        public event Action WinLevel;

        public LevelController(
            Builder.Builder builder,
            GridController gridController,
            AltarsController altarsController,
            StatuesController statuesController,
            RoundsController rounds,
            Transform levelRoot)
        {
            _builder = builder;
            _gridController = gridController;
            _altarsController = altarsController;
            _statuesController = statuesController;
            _rounds = rounds;
            _levelRoot = levelRoot;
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
            _rounds.Reset();
            
            if (_levelView.CellsRoot == null)
                throw new InvalidOperationException(
                    $"CellsRoot is missing in {_levelView.name}");

            await _gridController.SetupGrid(
                _levelConfig.GridSettings,
                _levelConfig.ViewSettings.cellsViewSettings,
                _levelView.CellsRoot);
            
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
            _gridController.Clear();

            if (_levelView != null)
                _builder.ReleaseLevelView(_levelView);

            _levelView = null;
            _levelConfig = null;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(LevelController));
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            if (!_isLoading)
                ClearLevel();
        }
    }
}