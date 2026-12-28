using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Loop;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Heroes
{
    public class HeroesController : ITickable
    {
        private readonly Builder.Builder _builder;
        private readonly BattleGrid _battleGrid;
        private readonly Transform _root;
        private readonly List<Hero> _heroes = new List<Hero>();

        private int _version;

        public HeroesController(Builder.Builder builder, 
            BattleGrid battleGrid, Transform root)
        {
            _builder = builder;
            _battleGrid = battleGrid;
            _root = root;
        }

        public async UniTask Spawn(string id, int level, Vector3 position)
        {
            var version = _version;
            var hero = await _builder.CreateHero(id, level, position, _root);

            if (version != _version || !hero.TryEnterGrid(_battleGrid))
            {
                _builder.Return(hero);
                return;
            }

            _heroes.Add(hero);
        }

        public void Tick(float deltaTime)
        {
            for (var i = _heroes.Count - 1; i >= 0; i--)
            {
                var hero = _heroes[i];
                hero.Tick(deltaTime);
                if (!hero.IsFinished) continue;

                _heroes.RemoveAt(i);
                _builder.Return(hero);
            }
        }

        public void Clear()
        {
            _version++;

            foreach (var hero in _heroes)
                _builder.Return(hero);

            _heroes.Clear();
        }
    }
}