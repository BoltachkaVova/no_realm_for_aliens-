using System;

namespace Puzzle.Core.Scripts.Data.Level
{
    [Serializable]
    public class LevelData
    {
        public Level Level;
    }
    
    [Serializable]
    public class Level
    {
        public int LevelID;
        public int Score;
    }
}