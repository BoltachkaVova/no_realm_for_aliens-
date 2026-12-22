using System;

namespace Puzzle.Core.Scripts.Data.App
{
    [Serializable]
    public class ProgressLevelsData
    {
        public int NormalLevel;
        public int NormalLevelID;
        
        public ProgressLevelsData()
        {
            NormalLevel = 1;
            NormalLevelID = 1;
        }

        public ProgressLevelsData(int normalLevel,
            int normalLevelID)
        {
            NormalLevel = normalLevel;
            NormalLevelID = normalLevelID;
        }
    }
}