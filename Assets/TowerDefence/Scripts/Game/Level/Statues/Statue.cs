using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    public class Statue : BasePoolObject
    {
        [SerializeField] private StatueView statueView;

        private StatueConfig _config;
        private StatueLevel _level;
        private StatueStage _stage;

        private HeroCell _cell;

        private float _energy;

        public int Level { get; private set; }

        public string HeroId => _config.HeroId;
        public bool IsMaxLevel => _config.IsMaxLevel(Level);

        public void Initialize(StatueConfig config,
            int level, HeroCell cell)
        {
            _config = config;
            _cell = cell;

            _energy = 0f;

            _stage = null;
            SetLevel(level);
            UpdateProgress();
        }

        private void SetLevel(int level)
        {
            _level = _config.GetLevel(level);
            var stage = _config.GetStage(level);

            Level = level;
            statueView.SetLevel(level);
            statueView.AnimateProgress(_energy / _level.EnergyToSpawn);

            if (_stage == stage) return;

            _stage = stage;
            statueView.SetStage(stage.View,
                stage.TypeStatue);
        }

        public void Upgrade()
        {
            if (IsMaxLevel) return;
            SetLevel(Level + 1);
        }

        public void ResetEnergy()
        {
            _energy = 0f;
        }

        public bool Tick(float deltaTime)
        {
            _energy += _cell.EnergyPerSecond * deltaTime;

            var isReady = _energy >= _level.EnergyToSpawn;
            if (isReady)
            {
                _energy -= _level.EnergyToSpawn;
                statueView.PlaySpawn();
            }

            UpdateProgress();
            return isReady;
        }

        private void UpdateProgress()
        {
            statueView.SetProgress(_energy / _level.EnergyToSpawn);
        }

        public override void ReturnToPool()
        {
            _config = null;
            _level = null;
            _stage = null;
            _cell = null;

            _energy = 0f;
            Level = 0;

            base.ReturnToPool();
        }
    }
}