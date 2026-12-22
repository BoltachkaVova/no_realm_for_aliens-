using System;

namespace Puzzle.Core.Scripts.Data.App
{
    [Serializable]
    public class LoopedGameData
    {
        public int IndexArray;
        public int IdPage;
        
        public LoopedGameData()
        {
            IndexArray = 0;
            IdPage = 0;
        }

        public LoopedGameData(int idPage, int indexArray)
        {
            IdPage = idPage;
            IndexArray = indexArray;
        }
    }
}