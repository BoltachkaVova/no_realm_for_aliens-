using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Projectiles;
using TowerDefence.Scripts.Game.Loop;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Enemies
{
    public class EnemiesController : ITickable
    {
        private readonly Builder.Builder _builder;
        private readonly GridController _grid;
        private readonly BattleGrid _battleGrid;
        private readonly ProjectilesController _projectiles;

        private readonly Transform _root;
        private readonly List<Enemy> _enemies = new List<Enemy>();

        private int _loading;
        private int _version;
        public event Action<string> EnemyKilled;

        public bool HasEnemies => _enemies.Count > 0 || _loading > 0;

        public EnemiesController(Builder.Builder builder,
            GridController grid, BattleGrid battleGrid,
            ProjectilesController projectiles, Transform root)
        {
            _builder = builder;
            _grid = grid;
            _battleGrid = battleGrid;
            _projectiles = projectiles;
            _root = root;
        }

        public async UniTask Spawn(string id, int level, int row, int rows)
        {
            var version = _version;
            _loading++;

            try
            {
                var enemy = await _builder.CreateEnemy(id, level,
                    _grid.GetEnemySpawnPosition(row, rows),
                    _grid.GetRowPosition(row, rows), _root);

                if (version != _version || !enemy.TryEnterGrid(_battleGrid, _projectiles))
                {
                    _builder.Return(enemy);
                    return;
                }

                _enemies.Add(enemy);
            }
            finally
            {
                if (version == _version) _loading--;
            }
        }

        public void Tick(float deltaTime)
        {
            for (var i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                enemy.Tick(deltaTime);
                if (!enemy.IsFinished) continue;

                _enemies.RemoveAt(i);
                EnemyKilled?.Invoke(enemy.Id);
                _builder.Return(enemy);
            }

#if UNITY_EDITOR
            if (UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame)
                foreach (var enemy in _enemies)
                    enemy.TakeDamage(30);
#endif
        }

        public void Clear()
        {
            _version++;
            _loading = 0;

            foreach (var enemy in _enemies)
                _builder.Return(enemy);

            _enemies.Clear();
        }
    }
}