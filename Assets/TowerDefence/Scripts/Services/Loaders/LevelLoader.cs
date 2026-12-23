using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TowerDefence.Scripts.Services.Loaders
{
    public class LevelLoader
    {
        private readonly LevelsConfig _levelsConfig;

        private AsyncOperationHandle<LevelConfig> _current;

        public LevelLoader(LevelsConfig levelsConfig)
        {
            _levelsConfig = levelsConfig;
        }

        public async UniTask<LevelConfig> Load(int levelId)
        {
            var reference = _levelsConfig.GetLevel(levelId);
            if (reference == null || !reference.RuntimeKeyIsValid())
            {
                Debug.LogError($"[Levels] Level {levelId} is not set in {_levelsConfig.name}");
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
