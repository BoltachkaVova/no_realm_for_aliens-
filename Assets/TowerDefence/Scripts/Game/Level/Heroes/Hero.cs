using TowerDefence.Scripts.Game.Configs.Heroes;
using TowerDefence.Scripts.Game.Level.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Heroes
{
    public class Hero : Unit
    {
        [SerializeField, Min(0f)] private float exitDistance = 3f;

        private HeroLevel _level;
        private Vector3 _home;

        public void Initialize(HeroConfig config, int level, Vector3 position)
        {
            _level = config.GetLevel(level);
            _home = position + Vector3.right * exitDistance;
            transform.position = position;

            SetupUnit(_level.HP, config.GetStage(level).Skin);
            unitView.PlayIdle();
        }

        protected override void OnTick(float deltaTime)
        {
            MoveTo(_home, _level.MoveSpeed, deltaTime);
        }
    }
}