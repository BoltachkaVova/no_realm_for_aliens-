using TowerDefence.Scripts.Game.Configs.Heroes;
using TowerDefence.Scripts.Game.Level.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Heroes
{
    public class Hero : Unit
    {
        [SerializeField, Min(0f)] private float exitDistance = 3f;

        private Vector3 _home;

        public override Team Team => Team.Hero;
        protected override Vector3 IdlePosition => _home;

        public void Initialize(HeroConfig config, int level, Vector3 position)
        {
            _home = position + Vector3.right * exitDistance;
            transform.position = position;

            SetupUnit(config.GetLevel(level), 
                config.GetStage(level).Skin, config.Attack);
            
            unitView.PlayIdle();
        }
    }
}