using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TowerDefence.Scripts.Services.Loaders
{
    public class LevelLoader
    {
        private readonly LevelsCatalogConfig _levelsCatalogConfig;

        private AsyncOperationHandle<LevelConfig> _current;

        public LevelLoader(LevelsCatalogConfig levelsCatalogConfig)
        {
            _levelsCatalogConfig = levelsCatalogConfig;
        }

        public async UniTask<LevelConfig> Load(int levelId)
        {
            var reference = _levelsCatalogConfig.GetLevel(levelId);
            if (reference == null || !reference.RuntimeKeyIsValid())
            {
                Debug.LogError($"[Levels] Level {levelId} is not set in {_levelsCatalogConfig.name}");
                return null;
            }

            var handle = Addressables.LoadAssetAsync<LevelConfig>(reference.RuntimeKey);
            try
            {
                await handle.ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"[Levels] Failed to load level {levelId}: {e.Message}");
                if (handle.IsValid())
                    Addressables.Release(handle);
                return null;
            }

            if (_current.IsValid())
                Addressables.Release(_current);

            _current = handle;
            return handle.Result;
        }
    }
}
