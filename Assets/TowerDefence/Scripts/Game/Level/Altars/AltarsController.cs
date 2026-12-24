using System;
using TowerDefence.Scripts.Game.Configs.Altar;
using TowerDefence.Scripts.Game.Level.Cells;
using TowerDefence.Scripts.Game.Level.Grid;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Altars
{
    public class AltarsController 
    {
        private readonly GridController _grid;

        public AltarsController(GridController grid)
        {
            _grid = grid;
        }
        public void RecalculateEnergy()
        {
            foreach (var cell in _grid.HeroCells)
                cell.ResetEnergy();

            foreach (var cell in _grid.AltarCells)
            {
                if (cell.Altar == null) continue;

                foreach (var ray in cell.Altar.Level.Rays)
                    ApplyRay(cell.Position, ray);
            }
        }

        private void ApplyRay(Vector2Int altarPosition, EnergyRay ray)
        {
            if (ray.Direction == EnergyDirection.All)
            {
                foreach (var cell in _grid.HeroCells)
                    cell.AddEnergy(ray.EnergyPerSecond);
                return;
            }

            var step = GetStep(ray.Direction);
            for (var position = altarPosition + ray.StartOffset; 
                _grid.IsInside(position); position += step)
            {
                if (_grid.TryGetCell<HeroCell>(position, out var cell))
                    cell.AddEnergy(ray.EnergyPerSecond);
            }
        }
        
        private static Vector2Int GetStep(EnergyDirection direction) => direction switch
        {
            EnergyDirection.Right => new Vector2Int(1, 0),
            EnergyDirection.UpRight => new Vector2Int(1, -1),
            EnergyDirection.DownRight => new Vector2Int(1, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };

       
    }
}