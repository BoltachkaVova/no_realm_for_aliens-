using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs.Levels;
using TowerDefence.Scripts.Game.Level.Enemies;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Loop;

namespace TowerDefence.Scripts.Game.Level.Waves
{
    public class WavesController : ITickable
    {
        private readonly RoundsController _rounds;
        private readonly EnemiesController _enemies;

        private readonly List<(float time, EnemySpawnSettings enemy, int rows)> _queue =
            new List<(float time, EnemySpawnSettings enemy, int rows)>();

        private RoundSettings[] _settings;
        private WaveSettings[] _waves;

        private int _nextWave;
        private float _time;
        private float _delay;

        private bool IsClear => _queue.Count == 0 && !_enemies.HasEnemies;

        public WavesController(RoundsController rounds, EnemiesController enemies)
        {
            _rounds = rounds;
            _enemies = enemies;
            _rounds.RoundStarted += OnRoundStarted;
        }

        public void Setup(RoundSettings[] settings)
        {
            _settings = settings;
            _waves = null;
            _queue.Clear();
        }

        private void OnRoundStarted(int round)
        {
            _waves = round <= _settings.Length ? _settings[round - 1].Waves : null;
            _queue.Clear();
            _nextWave = 0;
            _time = 0f;
            _delay = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (!_rounds.IsRunning || _waves == null) return;

            _time += deltaTime;
            UpdateNextWave(deltaTime);
            SpawnEnemies();

            if (_nextWave >= _waves.Length && IsClear)
                _rounds.FinishRound();
        }

        private void UpdateNextWave(float deltaTime)
        {
            if (_nextWave >= _waves.Length) return;

            var wave = _waves[_nextWave];
            if (wave.WaitForClear && !IsClear)
            {
                _delay = 0f;
                return;
            }

            _delay += deltaTime;
            if (_delay < wave.Delay) return;

            _delay = 0f;
            _nextWave++;

            foreach (var enemy in wave.Enemies)
                _queue.Add((_time + enemy.Position.x * wave.ColumnInterval, enemy, wave.Rows));
        }

        private void SpawnEnemies()
        {
            for (var i = _queue.Count - 1; i >= 0; i--)
            {
                var (time, enemy, rows) = _queue[i];
                if (time > _time) continue;

                _queue.RemoveAt(i);
                _enemies.Spawn(enemy.EnemyId, enemy.Level, enemy.Position.y, rows).Forget();
            }
        }
    }
}