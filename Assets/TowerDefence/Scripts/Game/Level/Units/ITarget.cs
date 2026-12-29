using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Units
{
    public interface ITarget
    {
        public Team Team { get; }
        
        public Vector2Int Cell { get; }
        public Vector3 Position { get; }
        public Vector3 AimPosition { get; }
        
        public bool IsAlive { get; }

        public void TakeDamage(int damage);

    }
}