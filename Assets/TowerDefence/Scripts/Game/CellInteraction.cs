using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Level.Statues;
using UnityEngine;

namespace TowerDefence.Scripts.Game
{
    public class CellInteraction : IDisposable
    {
        private const string TestStatueIdWarrior = "warrior";
        private const string TestStatueIdArcher = "archer";

        private readonly InputController _inputController;
        private readonly StatuesController _statues;

        public CellInteraction(InputController inputController,
            StatuesController statues)
        {
            _statues = statues;
            _inputController = inputController;
            _inputController.CellClicked += OnClickedCell;
        }

        private void OnClickedCell(BaseCell cell)
        {
            if (cell is not HeroCell hero) return;

            if (hero.IsBlocked)
            {
                Debug.Log($"Obstacle price: {hero.BreakPrice}", hero);
                return;
            }

            if (hero.IsFree)
                _statues.Place(hero, TestStatueIdWarrior, 1).Forget();
            else
                _statues.Upgrade(hero.Statue);
        }

        public void Dispose()
        {
            _inputController.CellClicked -= OnClickedCell;
        }
    }
}
