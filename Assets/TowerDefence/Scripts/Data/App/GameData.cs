using System;

namespace TowerDefence.Scripts.Data.App
{
    [Serializable]
    public class GameData
    {
        public ProgressLevelsData ProgressLevels;
        public SettingsData SettingsData;
        public RewardsData RewardsData;
        
        public GameData()
        {
            RewardsData = new RewardsData();
            SettingsData = new SettingsData();
            ProgressLevels = new ProgressLevelsData();
        }

        public GameData(ProgressLevelsData progressLevels, 
            SettingsData settingsData,
            RewardsData rewardsData)
        {
            RewardsData = rewardsData;
            ProgressLevels = progressLevels;
            SettingsData = settingsData;
        }
    }
}