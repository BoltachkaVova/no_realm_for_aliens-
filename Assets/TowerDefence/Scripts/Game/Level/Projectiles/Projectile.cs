using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Projectiles
{
    public class Projectile : BasePoolObject
    {
        private ITarget _target;
        private Vector3 _targetPosition;
        private float _speed;
        private int _damage;

        public bool IsFinished { get; private set; }

        public void Launch(Vector3 position, ITarget target, 
            int damage, float speed)
        {
            _target = target;
            _targetPosition = target.AimPosition;
            _damage = damage;
            _speed = speed;
            IsFinished = false;

            transform.position = position;
            RotateToTarget();
        }

        public void Tick(float deltaTime)
        {
            if (IsFinished) return;

            if (_target != null && !_target.IsAlive)
                _target = null;

            if (_target != null)
                _targetPosition = _target.AimPosition;

            RotateToTarget();
            transform.position = Vector3.MoveTowards(transform.position,
                _targetPosition, _speed * deltaTime);

            if (transform.position == _targetPosition)
                Hit();
        }

        private void Hit()
        {
            IsFinished = true;
            _target?.TakeDamage(_damage);
        }

        private void RotateToTarget()
        {
            var direction = _targetPosition - transform.position;
            if (direction != Vector3.zero)
                transform.right = direction;
        }

        public override void ReturnToPool()
        {
            _target = null;
            base.ReturnToPool();
        }
    }
}