using System.Linq;
using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Data.Level;
using Puzzle.Core.Scripts.Services.SaveSystem;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Puzzle.Core.Scripts.Services.Loaders
{
    public class LoopLevelsLoader
    {
        private const string LoopLevelAddress = "LoopData";
        private readonly ISaveSystem _saveSystem;

        private LevelsGenerate _loop;

        public LoopLevelsLoader(ISaveSystem saveSystem)
        {
            _saveSystem = saveSystem;
        }

        public async UniTask<int> GetCurrentLevelId()
        {
            _loop ??= await DeserializeJson();
            var data = _saveSystem.GetData.LoopedGameData;

            var page = _loop.Levels.FirstOrDefault(p => p.Page == data.IdPage);
            if (page == null || page.Indexes.Count == 0)
            {
                data.IdPage = 0;
                data.IndexArray = 0;
                page = _loop.Levels[0];
            }

            if (data.IndexArray >= page.Indexes.Count)
                data.IndexArray = 0;

            return page.Indexes[data.IndexArray];
        }

        public void MoveNext()
        {
            var loopedData = _saveSystem.GetData.LoopedGameData;
            var page = _loop.Levels.FirstOrDefault(o => o.Page == loopedData.IdPage);
            var pageSize = page?.Indexes.Count ?? 0;

            ++loopedData.IndexArray;
            if (loopedData.IndexArray < pageSize) return;

            loopedData.IndexArray = 0;
            ++loopedData.IdPage;

            if (loopedData.IdPage >= _loop.Levels.Count)
                loopedData.IdPage = 0;
        }


        private async UniTask<LevelsGenerate> DeserializeJson()
        {
            var handle = Addressables.LoadAssetAsync<TextAsset>(LoopLevelAddress);

            await handle;
            var result = handle.Result;
            var data = JsonUtility.FromJson<LevelsGenerate>(result.text);
            Addressables.Release(handle);
            return data;
        }
    }
}