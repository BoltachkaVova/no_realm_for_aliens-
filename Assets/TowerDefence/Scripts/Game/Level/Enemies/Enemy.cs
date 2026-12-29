using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Level.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Enemies
{
    public class Enemy : Unit
    {
        private Vector3 _finish;

        public override Team Team => Team.Enemy;
        protected override Vector3 IdlePosition => _finish;

        public void Initialize(EnemyConfig config, int level,
            Vector3 position, Vector3 target)
        {
            _finish = target;
            transform.position = position;

            SetupUnit(config.GetLevel(level), 
                config.GetStage(level).Skin, config.Attack);
            
            unitView.PlayWalk();
        }
    }
}