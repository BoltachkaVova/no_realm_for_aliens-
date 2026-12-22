using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Services.Loaders;
using Puzzle.Core.Scripts.Services.SaveSystem;

namespace Puzzle.Core.Scripts.Services
{
    public class LevelProgress
    {
        private readonly ISaveSystem _saveSystem;
        private readonly LoopLevelsLoader _loopLevelsLoader;
        private readonly int _maxLevels;
        
        public LevelProgress(ISaveSystem saveSystem,
            LoopLevelsLoader loopLevelsLoader,
            int maxLevels)
        {
            _saveSystem = saveSystem;
            _loopLevelsLoader = loopLevelsLoader;
            _maxLevels = maxLevels;
        }

        public async UniTask<int> GetCurrentLevelID()
        {
            var progress = _saveSystem.GetData.ProgressLevels;
            var isLoop = progress.NormalLevel > _maxLevels;
            var id = isLoop ? await _loopLevelsLoader.GetCurrentLevelId() : progress.NormalLevel;
            progress.NormalLevelID = id;
            _saveSystem.SaveData();
            return id;
        }

        public void CompleteLevel()
        {
            var progress = _saveSystem.GetData.ProgressLevels;
            var isLoop = progress.NormalLevel > _maxLevels;
            if(isLoop) _loopLevelsLoader.MoveNext();

            ++progress.NormalLevel;
            _saveSystem.SaveData();
        }
    }
}