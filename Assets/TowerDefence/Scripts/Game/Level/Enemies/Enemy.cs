using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Level.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Enemies
{
    public class Enemy : Unit
    {
        private EnemyLevel _level;
        private Vector3 _target;

        public void Initialize(EnemyConfig config, int level,
            Vector3 position, Vector3 target)
        {
            _level = config.GetLevel(level);
            _target = target;
            transform.position = position;

            SetupUnit(_level.HP, config.GetStage(level).Skin);
            unitView.PlayWalk();
        }

        protected override void OnTick(float deltaTime)
        {
            MoveTo(_target, _level.MoveSpeed, deltaTime);
        }
    }
}