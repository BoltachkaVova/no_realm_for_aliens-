using System;

namespace Puzzle.Core.Scripts.Data.App
{
    [Serializable]
    public class GameData
    {
        public ProgressLevelsData ProgressLevels;
        public SettingsData SettingsData;
        public LoopedGameData LoopedGameData;
        public RewardsData RewardsData;
        
        public GameData()
        {
            RewardsData = new RewardsData();
            SettingsData = new SettingsData();
            LoopedGameData = new LoopedGameData();
            ProgressLevels = new ProgressLevelsData();
        }

        public GameData(ProgressLevelsData progressLevels, 
            SettingsData settingsData,
            LoopedGameData loopedGameData,
            RewardsData rewardsData)
        {
            RewardsData = rewardsData;
            ProgressLevels = progressLevels;
            SettingsData = settingsData;
            LoopedGameData = loopedGameData;
        }
    }
}