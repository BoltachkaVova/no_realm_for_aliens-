using System.Collections.Generic;
using System.Linq;
using Puzzle.Core.Scripts.Data.Level;

namespace Puzzle.Core.Scripts.Editor.LoopLevels
{
    public static class LoopLevelsGenerator
    {
        public static LevelsGenerate Generate(LoopLevelsGeneratorSettings settings)
        {
            var random = settings.Seed == 0
                ? new System.Random()
                : new System.Random(settings.Seed);

            var normal = settings.Packs.SelectMany(p => p.Normal).ToList();
            var hard = settings.Packs.Select(p => p.Hard).ToList();
            var superHard = settings.Packs.Select(p => p.SuperHard).ToList();

            var recent = new Queue<int>();
            var result = new LevelsGenerate();

            for (var i = 0; i < settings.TotalLevels; i++)
            {
                var position = i % settings.PageSize;
                var candidates = position == settings.HardPosition ? hard
                    : position == settings.SuperHardPosition ? superHard
                    : normal;

                var level = Pick(candidates, recent, random);

                result.AddLevel(i / settings.PageSize, level);

                recent.Enqueue(level);
                if (recent.Count > settings.RepeatWindow)
                    recent.Dequeue();
            }

            return result;
        }

        // Берёт случайный уровень, которого не было среди последних; если таких нет — любой.
        private static int Pick(List<int> candidates, Queue<int> recent, System.Random random)
        {
            var fresh = candidates.Where(level => !recent.Contains(level)).ToList();
            var pool = fresh.Count > 0 ? fresh : candidates;
            return pool[random.Next(pool.Count)];
        }
    }
}
