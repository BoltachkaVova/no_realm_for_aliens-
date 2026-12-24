using TowerDefence.Scripts.Game.Configs.Statues;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    public class Statue : BasePoolObject
    {
        private StatueLevel _level;
        private HeroCell _cell;
        
        private float _energy;
        
        public void Initialize(StatueLevel level, HeroCell cell)
        {
            _level = level;
            _cell = cell;
            _energy = 0f;
        }
        
        public void Tick(float deltaTime)
        {
            _energy += _cell.EnergyPerSecond * deltaTime;
            if (_energy < _level.EnergyToSpawn) return;

            _energy -= _level.EnergyToSpawn;
            Debug.Log($"[Statue] Spawn hero at {_cell.Position}", this);
        }
    }
}