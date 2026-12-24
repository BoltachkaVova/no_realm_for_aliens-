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
        private const string TestStatueId = "archer";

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
            var info = cell is HeroCell { IsBlocked: true } hero
                ? $"blocked, price {hero.BreakPrice}"
                : "free";

            Debug.Log($"[Cell] {cell.GetType().Name} {cell.Position} {info}", cell);

            if (cell is HeroCell { IsFree: true } freeCell)
                _statues.Place(freeCell, TestStatueId, 1).Forget();
        }

        public void Dispose()
        {
            _inputController.CellClicked -= OnClickedCell;
        }
    }
}