using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    public class Statue : BasePoolObject
    {
        [SerializeField] private StatueView statueView = new();

        private StatueConfig _config;
        private StatueLevel _level;
        private StatueStage _stage;

        private HeroCell _cell;

        private float _energy;

        public int Level { get; private set; }

        public string HeroId => _config.HeroId;
        public bool IsMaxLevel => _config.IsMaxLevel(Level);

        public void Initialize(
            StatueConfig config,
            int level,
            HeroCell cell)
        {
            _config = config;
            _cell = cell;

            _energy = 0f;

            _stage = null;
            SetLevel(level);
        }

        private void SetLevel(int level)
        {
            _level = _config.GetLevel(level);
            var stage = _config.GetStage(level);
            Level = level;
            statueView.SetLevel(level);

            if (_stage == stage) return;

            _stage = stage;
            statueView.SetStage(stage.View);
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

        public void Tick(float deltaTime)
        {
            _energy += _cell.EnergyPerSecond * deltaTime;

            if (_energy < _level.EnergyToSpawn)
                return;

            _energy -= _level.EnergyToSpawn;

            Debug.Log(
                $"[Statue] Spawn {HeroId}, level {Level} at {_cell.Position}",
                this);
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
