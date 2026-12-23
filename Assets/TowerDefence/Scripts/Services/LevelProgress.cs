using System;
using TowerDefence.Scripts.Services.SaveSystem;

namespace TowerDefence.Scripts.Services
{
    public class LevelProgress
    {
        private readonly ISaveSystem _saveSystem;
        private readonly int _maxLevels;
        
        public LevelProgress(ISaveSystem saveSystem, int maxLevels)
        {
            _saveSystem = saveSystem;
            _maxLevels = maxLevels;
        }

        public int GetCurrentLevelID()
        {
            var progress = _saveSystem.GetData.ProgressLevels;
            progress.NormalLevelID = Math.Min(progress.NormalLevel, _maxLevels);
            _saveSystem.SaveData();
            return progress.NormalLevelID;
        }

        public void CompleteLevel()
        {
            var progress = _saveSystem.GetData.ProgressLevels;
            if (progress.NormalLevel < _maxLevels)
                ++progress.NormalLevel;

            _saveSystem.SaveData();
        }
    }
}
