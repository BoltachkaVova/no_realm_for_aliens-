using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Projectiles;
using TowerDefence.Scripts.Game.Level.Rounds;
using TowerDefence.Scripts.Game.Loop;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Heroes
{
    public class HeroesController : ITickable
    {
        private readonly Builder.Builder _builder;
        private readonly BattleGrid _battleGrid;
        private readonly RoundsController _rounds;
        private readonly Transform _root;
        private readonly ProjectilesController _projectiles;
        private readonly List<Hero> _heroes = new List<Hero>();

        private int _loading;
        private int _version;

        public bool HasHeroes => _heroes.Count > 0 || _loading > 0;

        public event Action HeroesLost;

        public HeroesController(Builder.Builder builder,
            BattleGrid battleGrid, RoundsController rounds,
            ProjectilesController projectiles, Transform root)
        {
            _builder = builder;
            _battleGrid = battleGrid;
            _rounds = rounds;
            _root = root;
            _projectiles = projectiles;

            _rounds.RoundFinished += OnRoundFinished;
        }


        public async UniTask Spawn(string id, int level, Vector3 position)
        {
            var version = _version;
            _loading++;

            try
            {
                var hero = await _builder.CreateHero(id, level, position, _root);

                if (version != _version || !hero.TryEnterGrid(_battleGrid, _projectiles))
                {
                    _builder.Return(hero);
                    return;
                }

                _heroes.Add(hero);
            }
            finally
            {
                if (version == _version)
                {
                    _loading--;
                    if (!HasHeroes) HeroesLost?.Invoke();
                }
            }
        }


        public void Tick(float deltaTime)
        {
            if (!_rounds.IsRunning) return;
            for (var i = _heroes.Count - 1; i >= 0; i--)
            {
                var hero = _heroes[i];
                hero.Tick(deltaTime);
                if (!hero.IsFinished) continue;

                _heroes.RemoveAt(i);
                _builder.Return(hero);

                if (!HasHeroes) HeroesLost?.Invoke();
            }
        }


        private void OnRoundFinished(int obj) => Clear();

        public void Clear()
        {
            _version++;
            _loading = 0;

            foreach (var hero in _heroes)
                _builder.Return(hero);

            _heroes.Clear();
        }
    }
}