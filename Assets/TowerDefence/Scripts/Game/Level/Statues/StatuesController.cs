using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Loop;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    public class StatuesController : ITickable
    {
        private readonly Builder.Builder _builder;
        private readonly RoundsController _rounds;
        private readonly List<Statue> _statues = new List<Statue>();

        private bool _isPlacing;
        private int _version;

        public StatuesController(Builder.Builder builder,
            RoundsController rounds)
        {
            _builder = builder;
            _rounds = rounds;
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
                _statues.Add(statue);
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
                !_statues.Contains(statue)) return;
            statue.Upgrade();
        }

        public void Tick(float deltaTime)
        {
            if (!_rounds.IsRunning) return;
            foreach (var statue in _statues)
                statue.Tick(deltaTime);
        }

        public void Clear()
        {
            _version++;

            foreach (var statue in _statues)
                _builder.Return(statue);

            _statues.Clear();
        }
    }
}
