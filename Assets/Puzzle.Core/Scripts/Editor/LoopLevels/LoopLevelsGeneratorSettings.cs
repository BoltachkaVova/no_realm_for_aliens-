using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Puzzle.Core.Scripts.Editor.LoopLevels
{
    public class LoopLevelsGeneratorSettings : ScriptableObject
    {
        [Tooltip("Уровни пака по порядку. Предпоследний — hard, последний — super hard.")]
        [SerializeField] private List<LevelsPack> packs = new List<LevelsPack>();

        [Header("Pages")]
        [Min(1)] [SerializeField] private int totalLevels = 900;
        [Min(1)] [SerializeField] private int pageSize = 9;
        [SerializeField] private int hardPosition = 3;
        [SerializeField] private int superHardPosition = 8;

        [Header("Random")]
        [Tooltip("Уровень не повторится, пока не пройдёт столько других уровней.")]
        [Min(0)] [SerializeField] private int repeatWindow = 9;
        [Tooltip("0 — каждый раз новый результат.")]
        [SerializeField] private int seed;

        [Header("Output")]
        [SerializeField] private string outputPath = "Assets/Puzzle.Core/Levels/LoopData.json";

        public IReadOnlyList<LevelsPack> Packs => packs;
        public int TotalLevels => totalLevels;
        public int PageSize => pageSize;
        public int HardPosition => hardPosition;
        public int SuperHardPosition => superHardPosition;
        public int RepeatWindow => repeatWindow;
        public int Seed => seed;
        public string OutputPath => outputPath;

        public void SetDefaultPacks()
        {
            packs = new List<LevelsPack>
            {
                new LevelsPack(1, 11, 12, 13, 15, 16, 17, 18, 14, 19),
                new LevelsPack(2, 21, 22, 23, 25, 26, 27, 28, 30, 24, 29),
                new LevelsPack(3, 31, 32, 33, 35, 36, 37, 38, 40, 34, 39),
                new LevelsPack(4, 41, 42, 43, 45, 46, 47, 48, 50, 44, 49),
                new LevelsPack(5, 51, 52, 53, 55, 56, 57, 58, 54, 59),
                new LevelsPack(6, 61, 62, 63, 65, 66, 67, 68, 70, 64, 69),
                new LevelsPack(7, 71, 72, 73, 75, 76, 77, 78, 80, 74, 79)
            };
        }

        public List<string> Validate()
        {
            var errors = new List<string>();

            if (packs.Count == 0)
                errors.Add("Нет ни одного пака.");

            if (hardPosition < 0 || hardPosition >= pageSize)
                errors.Add($"Hard position должна быть от 0 до {pageSize - 1}.");

            if (superHardPosition < 0 || superHardPosition >= pageSize)
                errors.Add($"Super hard position должна быть от 0 до {pageSize - 1}.");

            if (hardPosition == superHardPosition)
                errors.Add("Hard и super hard не могут стоять на одной позиции.");

            if (!outputPath.StartsWith("Assets/") || !outputPath.EndsWith(".json"))
                errors.Add("Output path должен начинаться с Assets/ и заканчиваться на .json.");

            // имя файла становится адресом в Addressables, LoopLevelsLoader грузит по "LoopData"
            if (Path.GetFileNameWithoutExtension(outputPath) != "LoopData")
                errors.Add("Файл должен называться LoopData.json — по этому адресу его грузит LoopLevelsLoader.");

            var ids = new HashSet<int>();
            foreach (var pack in packs)
            {
                if (!ids.Add(pack.Id))
                    errors.Add($"Пак {pack.Id} указан несколько раз.");

                if (pack.Levels.Count < 3)
                    errors.Add($"В паке {pack.Id} меньше 3 уровней: нужен хотя бы один обычный, hard и super hard.");
            }

            return errors;
        }
    }

    [Serializable]
    public class LevelsPack
    {
        public int Id;
        public List<int> Levels = new List<int>();

        public LevelsPack() { }

        public LevelsPack(int id, params int[] levels)
        {
            Id = id;
            Levels = new List<int>(levels);
        }

        public int Hard => Levels[^2];
        public int SuperHard => Levels[^1];
        public IEnumerable<int> Normal => Levels.GetRange(0, Levels.Count - 2);
    }
}
