using System;
using TowerDefence.Scripts.Game.Configs.Experience;
using TowerDefence.Scripts.Game.Level.Enemies;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Experience
{
    public class ExperienceController
    {
        private readonly ExperienceConfig _config;

        private int[] _levels = Array.Empty<int>();
        private int _experience;

        public int Level { get; private set; }
        public bool IsMaxLevel => Level >= _levels.Length;

        public float Progress => IsMaxLevel
            ? 1f
            : (float) _experience / _levels[Level];

        public event Action<int> LevelUp;

        public ExperienceController(ExperienceConfig config,
            EnemiesController enemies)
        {
            _config = config;
            enemies.EnemyKilled += OnEnemyKilled;
        }

        public void Setup(int[] levels)
        {
            _levels = levels;
            _experience = 0;
            Level = 0;
        }

        private void OnEnemyKilled(string id) =>
            Add(_config.GetReward(ExperienceType.EnemyKill, id));

        private void Add(int amount)
        {
            if (IsMaxLevel) return;

            _experience += amount;

            while (!IsMaxLevel && _experience >= _levels[Level])
            {
                _experience -= _levels[Level];
                Level++;
                LevelUp?.Invoke(Level);
            }

            Debug.Log($"[Experience] +{amount}, level {Level}, progress {Progress:P0}");
        }
    }
}