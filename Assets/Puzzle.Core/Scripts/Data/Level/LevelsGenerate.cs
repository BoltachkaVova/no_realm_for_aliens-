using System;
using System.Collections.Generic;
using System.Linq;

namespace Puzzle.Core.Scripts.Data.Level
{
    [Serializable]
    public class LevelsGenerate
    {
        public List<MyDictionary> Levels;

        public LevelsGenerate()
        {
            Levels = new List<MyDictionary>();
        }

        public void AddLevel(int page, int id)
        {
            var pag = Levels.FirstOrDefault(o => o.Page == page);
            if (pag == null)
            {
                pag = new MyDictionary { Page = page };
                Levels.Add(pag);
            }

            pag.Indexes.Add(id);
        }

        [Serializable]
        public class MyDictionary
        {
            public int Page;
            public List<int> Indexes = new List<int>();
        }
    }
}