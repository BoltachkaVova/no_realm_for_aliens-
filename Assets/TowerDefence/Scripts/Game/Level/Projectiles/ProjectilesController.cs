using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs.Units;
using TowerDefence.Scripts.Game.Level.Units;
using TowerDefence.Scripts.Game.Loop;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Projectiles
{
    public class ProjectilesController : ITickable
    {
        private readonly Builder.Builder _builder;
        private readonly Transform _root;
        private readonly List<Projectile> _projectiles = new List<Projectile>();

        private int _version;
        private bool _isStopped;

        public ProjectilesController(Builder.Builder builder, Transform root)
        {
            _builder = builder;
            _root = root;
        }

        public async UniTask Launch(AttackConfig attack,
            Vector3 position, ITarget target, int damage)
        {
            if (_isStopped) return;

            var version = _version;
            var projectile = await _builder.CreateProjectile(
                attack.ProjectilePrefab, _root);

            if (version != _version || !target.IsAlive)
            {
                _builder.Return(projectile);
                return;
            }

            projectile.Launch(position, target, damage, attack.ProjectileSpeed);
            projectile.Setup();
            _projectiles.Add(projectile);
        }

        public void Tick(float deltaTime)
        {
            var version = _version;

            for (var i = _projectiles.Count - 1; i >= 0; i--)
            {
                var projectile = _projectiles[i];
                projectile.Tick(deltaTime);

                if (version != _version) return;
                if (!projectile.IsFinished) continue;

                _projectiles.RemoveAt(i);
                _builder.Return(projectile);
            }
        }

        public void Stop()
        {
            Clear();
            _isStopped = true;
        }

        public void Clear()
        {
            _version++;
            _isStopped = false;

            foreach (var projectile in _projectiles)
                _builder.Return(projectile);

            _projectiles.Clear();
        }
    }
}