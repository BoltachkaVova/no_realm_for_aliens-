using System;

namespace TowerDefence.Scripts.Data.App
{
    [Serializable]
    public class SettingsData
    {
        public bool IsSound;
        public bool IsMusic;
        public bool IsVibration;
        
        public SettingsData()
        {
            IsSound = true;
            IsMusic = true;
            IsVibration = true;
        }

        public SettingsData(bool isSound,
            bool isMusic, bool isVibration)
        {
            IsSound = isSound;
            IsMusic = isMusic;
            IsVibration = isVibration;
        }
        
    }
}