using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Altar;
using TowerDefence.Scripts.Game.Configs.Levels;
using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level.Altars;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Level.Obstacles;
using TowerDefence.Scripts.Game.Level.Statues;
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
        private readonly AltarCatalogConfig _altarCatalog;
        private readonly StatueCatalogConfig _statueCatalog;

        public Builder(
            Pool pool,
            PrefabsConfig prefabsConfig,
            BuilderConfig builderConfig,
            GameLoop gameLoop,
            AltarCatalogConfig altarCatalog,
            StatueCatalogConfig statueCatalog)
        {
            _pool = pool;
            _prefabsConfig = prefabsConfig;
            _builderConfig = builderConfig;
            _gameLoop = gameLoop;
            _altarCatalog = altarCatalog;
            _statueCatalog = statueCatalog;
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

        public async UniTask<Obstacle> CreateObstacle(Transform parent,
            CellsViewSettings settings)
        {
            var obstacle = await _pool.GetAsync<Obstacle>
                (settings.obstaclePrefab, parent);
            obstacle.Setup();
            return obstacle;
        }

        public void Return(BasePoolObject instance)
        {
            _pool.Return(instance);
        }

        public async UniTask<Altar> CreateAltar(string id,
            int level, Transform parent)
        {
            var altarLevel = _altarCatalog.Get(id).GetLevel(level);
            var altar = await _pool.GetAsync<Altar>(altarLevel.Prefab, parent);

            altar.Setup();
            altar.Initialize(altarLevel);

            return altar;
        }


        public async UniTask<Statue> CreateStatue(string id,
            int level, HeroCell cell)
        {
            var config = _statueCatalog.Get(id);

            if (config == null)
                throw new InvalidOperationException(
                    $"Statue config '{id}' not found.");

            var statue = await _pool.GetAsync<Statue>(
                config.Prefab,
                cell.transform);

            try
            {
                statue.Initialize(config, level, cell);
                statue.Setup();

                return statue;
            }
            catch
            {
                _pool.Return(statue);
                throw;
            }
        }

        public void ReleaseLevelView(BaseLevelView view)
        {
            if (view == null)
                return;

            Addressables.ReleaseInstance(view.gameObject);
        }
    }
}