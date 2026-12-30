using System;
using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    public class Statue : BasePoolObject, ITarget
    {
        [SerializeField] private StatueView statueView;
        [SerializeField] private HealthBar healthBar;
        [SerializeField] private float aimHeight = 0.2f;

        private StatueConfig _config;
        private StatueLevel _level;
        private StatueStage _stage;

        private HeroCell _cell;
        private BattleGrid _grid;

        private float _energy;

        public int Level { get; private set; }

        public string Id { get; private set; }
        public string HeroId => _config.HeroId;
        public bool IsMaxLevel => _config.IsMaxLevel(Level);

        public int Health { get; private set; }
        public Team Team => Team.Hero;
        public Vector2Int Cell { get; private set; }
        public Vector3 Position => transform.position;
        public Vector3 AimPosition => transform.position + Vector3.up * aimHeight;
        public bool IsAlive => Health > 0;

        public event Action<Statue> Broken;

        public void Initialize(StatueConfig config,
            int level, HeroCell cell)
        {
            _config = config;
            _cell = cell;
            Id = config.ID;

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
            Health = _level.HP;
            healthBar.ResetBar();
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

        public void Restore()
        {
            if (!IsAlive) _grid.Add(this);

            Health = _level.HP;
            _energy = 0f;

            gameObject.SetActive(true);
            healthBar.ResetBar();
            statueView.AnimateProgress(0f);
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

        public void EnterGrid(BattleGrid grid)
        {
            _grid = grid;
            Cell = grid.GetCell(transform.position);
            _grid.Add(this);
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0) return;

            Health = Mathf.Max(0, Health - damage);
            healthBar.SetProgress((float) Health / _level.HP);

            if (IsAlive) return;

            _grid.Remove(this);
            gameObject.SetActive(false);
            Broken?.Invoke(this);
        }

        public override void ReturnToPool()
        {
            _config = null;
            _level = null;
            _stage = null;
            _cell = null;
            _grid = null;
            Health = 0;

            _energy = 0f;
            Level = 0;

            base.ReturnToPool();
        }
    }
}