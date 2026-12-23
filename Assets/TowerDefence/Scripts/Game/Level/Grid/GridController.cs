using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Grid
{
    public class GridController
    {
        private readonly Builder.Builder _builder;
        private readonly CameraController _cameraController;

        private readonly Dictionary<Vector2Int, BaseCell> _cells = new();

        private readonly List<HeroCell> _heroCells = new();
        private readonly List<AltarCell> _altarCells = new();

        private GridSettings _gridSettings;
        private CellsViewSettings _viewSettings;
        private GridLayout _layout;

        private Transform _cellsRoot;
        private bool _isBuilding;

        public IReadOnlyList<HeroCell> HeroCells => _heroCells;
        public IReadOnlyList<AltarCell> AltarCells => _altarCells;

        public GridController(
            Builder.Builder builder,
            CameraController cameraController)
        {
            _builder = builder;
            _cameraController = cameraController;
        }

        public async UniTask SetupGrid(
            GridSettings gridSettings,
            CellsViewSettings viewSettings,
            Transform cellsRoot)
        {
            if (_isBuilding)
                throw new InvalidOperationException("Grid is already building.");

            Clear();

            _isBuilding = true;

            _gridSettings = gridSettings;
            _viewSettings = viewSettings;
            _cellsRoot = cellsRoot;

            try
            {
                UpdateLayout();

                var rows = _gridSettings.Rows;

                for (var y = 0; y < rows.Length; y++)
                {
                    var cells = rows[y].Cells;

                    for (var x = 0; x < cells.Length; x++)
                    {
                        var position = new Vector2Int(x, y);
                        await CreateCell(cells[x], position);
                    }
                }
            }
            catch
            {
                ClearCells();
                throw;
            }
            finally
            {
                _isBuilding = false;
            }
        }

        private async UniTask CreateCell(
            CellType type,
            Vector2Int position)
        {
            var localPosition = _layout.GetLocalPosition(position);

            switch (type)
            {
                case CellType.Empty:
                    break;

                case CellType.Hero:
                {
                    var cell = await _builder.CreateHeroCell(
                        _cellsRoot,
                        position,
                        localPosition,
                        _viewSettings);

                    _cells.Add(position, cell);
                    _heroCells.Add(cell);
                    break;
                }

                case CellType.Altar:
                {
                    var cell = await _builder.CreateAltarCell(
                        _cellsRoot,
                        position,
                        localPosition,
                        _viewSettings);

                    _cells.Add(position, cell);
                    _altarCells.Add(cell);
                    break;
                }

                case CellType.Blocked:
                    // TODO: добавить визуал заблокированной ячейки
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public void UpdateLayout()
        {
            if (_cellsRoot == null)
                return;

            var bounds = _cameraController.GetSafeWorldBounds();

            _layout = new GridLayout(
                _gridSettings,
                _viewSettings,
                bounds);

            var position = _layout.RootPosition;

            _cellsRoot.position = new Vector3(
                position.x,
                position.y,
                _cellsRoot.position.z);

            _cellsRoot.localScale = Vector3.one * _layout.Scale;

            foreach (var cell in _cells.Values)
            {
                cell.transform.localPosition =
                    _layout.GetLocalPosition(cell.Position);
            }
        }

        public bool TryGetCell(Vector2Int position, out BaseCell cell)
        {
            return _cells.TryGetValue(position, out cell);
        }

        public bool TryGetCell<T>(Vector2Int position, out T cell)
            where T : BaseCell
        {
            if (_cells.TryGetValue(position, out var result)
                && result is T typedCell)
            {
                cell = typedCell;
                return true;
            }

            cell = null;
            return false;
        }

        public void Clear()
        {
            if (_isBuilding)
                throw new InvalidOperationException(
                    "Cannot clear the grid while building.");

            ClearCells();
        }

        private void ClearCells()
        {
            foreach (var cell in _cells.Values)
                _builder.Return(cell);

            _cells.Clear();
            _heroCells.Clear();
            _altarCells.Clear();

            _cellsRoot = null;
            _gridSettings = null;
            _viewSettings = null;
            _layout = null;
        }
    }
}