using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Heroes;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Loop;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    public class StatuesController : ITickable
    {
        private readonly Builder.Builder _builder;
        private readonly RoundsController _rounds;
        private readonly HeroesController _heroes;
        private readonly BattleGrid _grid;
        private readonly List<Statue> _statues = new List<Statue>();

        private bool _isPlacing;
        private int _version;

        public bool HasStatues
        {
            get
            {
                foreach (var statue in _statues)
                    if (statue.IsAlive)
                        return true;

                return false;
            }
        }

        public event Action StatuesLost;
        public event Action<string> StatueUpgraded;

        public StatuesController(Builder.Builder builder,
            RoundsController rounds, HeroesController heroes,
            BattleGrid grid)
        {
            _builder = builder;
            _rounds = rounds;
            _heroes = heroes;
            _grid = grid;

            _rounds.RoundFinished += OnRoundFinished;
        }

        public async UniTask Place(HeroCell cell, string id, int level)
        {
            if (_rounds.IsRunning || _isPlacing || !cell.IsFree) return;

            _isPlacing = true;
            var version = _version;

            try
            {
                var statue = await _builder.CreateStatue(id, level, cell);
                if (version != _version || _rounds.IsRunning)
                {
                    _builder.Return(statue);
                    return;
                }

                cell.SetStatue(statue);
                statue.EnterGrid(_grid);
                _statues.Add(statue);
                statue.Broken += OnStatueBroken;
            }
            finally
            {
                _isPlacing = false;
            }
        }

        public void Upgrade(Statue statue)
        {
            if (_rounds.IsRunning ||
                statue == null ||
                !_statues.Contains(statue) ||
                statue.IsMaxLevel) return;

            statue.Upgrade();
            StatueUpgraded?.Invoke(statue.Id);
        }

        public void Tick(float deltaTime)
        {
            if (!_rounds.IsRunning) return;
            foreach (var statue in _statues)
            {
                if (!statue.IsAlive) continue;
                if (statue.Tick(deltaTime))
                    _heroes.Spawn(statue.HeroId, statue.Level,
                        statue.transform.position).Forget();
            }
        }

        private void OnRoundFinished(int round)
        {
            foreach (var statue in _statues)
                statue.Restore();
        }

        private void OnStatueBroken(Statue statue)
        {
            if (!HasStatues)
                StatuesLost?.Invoke();
        }

        private void Release(Statue statue)
        {
            statue.Broken -= OnStatueBroken;
            _builder.Return(statue);
        }

        public void Clear()
        {
            _version++;

            foreach (var statue in _statues)
                Release(statue);

            _statues.Clear();
        }
    }
}