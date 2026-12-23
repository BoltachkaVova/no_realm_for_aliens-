using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Loop;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TowerDefence.Scripts.Game.Level.Builder
{
    public class Builder
    {
        private readonly Pool _pool;
        private readonly PrefabsConfig _prefabsConfig;
        private readonly BuilderConfig _builderConfig;
        private readonly GameLoop _gameLoop;

        public Builder(
            Pool pool,
            PrefabsConfig prefabsConfig,
            BuilderConfig builderConfig,
            GameLoop gameLoop)
        {
            _pool = pool;
            _prefabsConfig = prefabsConfig;
            _builderConfig = builderConfig;
            _gameLoop = gameLoop;
        }

        public async UniTask<BaseLevelView> CreateLevelView(
            LevelViewSettings settings,
            Transform parent)
        {
            var handle = Addressables.InstantiateAsync(
                settings.levelPrefab.RuntimeKey,
                parent);

            try
            {
                await handle.Task;

                if (handle.Status != AsyncOperationStatus.Succeeded)
                    throw handle.OperationException;

                var instance = handle.Result;

                if (!instance.TryGetComponent<BaseLevelView>(out var view))
                {
                    throw new InvalidOperationException(
                        $"Prefab {instance.name} has no BaseLevelView");
                }

                view.transform.localPosition = Vector3.zero;

                return view;
            }
            catch
            {
                if (handle.IsValid())
                    Addressables.Release(handle);

                throw;
            }
        }

        public async UniTask<HeroCell> CreateHeroCell(
            Transform parent,
            Vector2Int position,
            Vector3 localPosition,
            CellsViewSettings settings)
        {
            var cell = await _pool.GetAsync<HeroCell>(
                _prefabsConfig.HeroesCellPrefab,
                parent);

            try
            {
                cell.transform.localPosition = localPosition;
                cell.Initialize(position, settings.Background);
                cell.Setup();

                return cell;
            }
            catch
            {
                _pool.Return(cell);
                throw;
            }
        }

        public async UniTask<AltarCell> CreateAltarCell(
            Transform parent,
            Vector2Int position,
            Vector3 localPosition,
            CellsViewSettings settings)
        {
            var cell = await _pool.GetAsync<AltarCell>(
                _prefabsConfig.AltarCellPrefab,
                parent);

            try
            {
                cell.transform.localPosition = localPosition;
                cell.Initialize(position, settings.Background);
                cell.SetupIcon(settings.Icon);
                cell.Setup();

                return cell;
            }
            catch
            {
                _pool.Return(cell);
                throw;
            }
        }

        public void Return(BasePoolObject instance)
        {
            _pool.Return(instance);
        }

        public void ReleaseLevelView(BaseLevelView view)
        {
            if (view == null)
                return;

            Addressables.ReleaseInstance(view.gameObject);
        }
    }
}