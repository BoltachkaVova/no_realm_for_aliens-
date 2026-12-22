using System;
using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Data.Level;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Puzzle.Core.Scripts.Services.Loaders
{
    public class LevelLoader
    {
        private const string LevelAddress = "Level_";

        public async UniTask<LevelData> Load(int levelId)
        {
            var handle = Addressables.LoadAssetAsync<TextAsset>(LevelAddress + levelId);
            try
            {
                await handle.ToUniTask();
                return JsonUtility.FromJson<LevelData>(handle.Result.text);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Levels] Failed to load {LevelAddress}{levelId}: {e.Message}");
                return null;
            }
            finally
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }
        }
    }
}