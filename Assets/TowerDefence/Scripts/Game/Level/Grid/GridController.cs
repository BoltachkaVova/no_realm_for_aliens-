using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs.Levels;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Cells;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Grid
{
    public class GridController
    {
        private readonly Builder.Builder _builder;
        private readonly CameraController _cameraController;

        private readonly Dictionary<Vector2Int, BaseCell> _cells = new Dictionary<Vector2Int, BaseCell>();

        private readonly List<HeroCell> _heroCells = new List<HeroCell>();
        private readonly List<AltarCell> _altarCells = new List<AltarCell>();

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
            CellSettings settings,
            Vector2Int position)
        {
            var localPosition = _layout.GetLocalPosition(position);

            switch (settings.Type)
            {
                case CellType.Empty:
                    break;

                case CellType.Hero:
                case CellType.Blocked:
                {
                    var cell = await _builder.CreateHeroCell(
                        _cellsRoot, position, localPosition,
                        _viewSettings);

                    _cells.Add(position, cell);
                    _heroCells.Add(cell);

                    if (settings.Type == CellType.Blocked)
                    {
                        var obstacle = await _builder.CreateObstacle
                            (cell.transform, _viewSettings);
                        cell.Block(settings.BreakPrice, obstacle);
                    }

                    break;
                }

                case CellType.Altar:
                {
                    var cell = await _builder.CreateAltarCell(
                        _cellsRoot, position, localPosition,
                        _viewSettings);

                    _cells.Add(position, cell);
                    _altarCells.Add(cell);
                    if (settings.HasAltar)
                    {
                        var altar = await _builder.CreateAltar(settings.AltarId,
                            settings.AltarLevel, cell.transform);
                        cell.SetAltar(altar);
                    }
                    break;
                }

                default:
                    throw new ArgumentOutOfRangeException(nameof(settings.Type), settings.Type, null);
            }
        }

        public void UpdateLayout()
        {
            if (_cellsRoot == null)
                return;

            var bounds = _cameraController.GetSafeWorldBounds();
            var world = _cameraController.GetWorldBounds();
            bounds.yMin = world.yMin;
            bounds.yMax = world.yMax;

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

        public bool TryGetCellAt(Vector3 worldPosition, out BaseCell cell)
        {
            cell = null;
            if (_layout == null) return false;

            var local = _cellsRoot.InverseTransformPoint(worldPosition);
            return TryGetCell(_layout.GetGridPosition(local), out cell);
        }

        private bool TryGetCell(Vector2Int position, out BaseCell cell)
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
        
        public float Left => GetCellPosition(Vector2Int.zero).x
                             - _viewSettings.CellSize.x * _layout.Scale * 0.5f;

        public float EnemySpawnX => _cameraController.GetSafeWorldBounds().xMax + 1f;

        public Vector3 GetCellPosition(Vector2Int position)
        {
            return _cellsRoot.TransformPoint(_layout.GetLocalPosition(position));
        }

        public Vector3 GetRowPosition(int row, int rows)
        {
            var gridRows = _gridSettings.Rows.Length;
            if (rows <= 0) rows = gridRows;

            var first = GetCellPosition(Vector2Int.zero);
            var last = GetCellPosition(new Vector2Int(0, gridRows - 1));
            return Vector3.Lerp(first, last, rows > 1 ? row / (rows - 1f) : 0.5f);
        }

        public Vector3 GetEnemySpawnPosition(int row, int rows)
        {
            var position = GetRowPosition(row, rows);
            position.x = EnemySpawnX;
            return position;
        }

        public void BreakObstacle(HeroCell cell)
        {
            if (!cell.IsBlocked) return;

            _builder.Return(cell.Obstacle);
            cell.Unblock();
        }
        
        public bool IsInside(Vector2Int position)
        {
            var rows = _gridSettings.Rows;
            return position.y >= 0 && position.y < rows.Length
                                   && position.x >= 0 && position.x < rows[position.y].Cells.Length;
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
            ReturnToPool();

            _cells.Clear();
            _heroCells.Clear();
            _altarCells.Clear();

            _cellsRoot = null;
            _gridSettings = null;
            _viewSettings = null;
            _layout = null;
        }

        private void ReturnToPool()
        {
            foreach (var cell in _heroCells)
            {
                if (cell.Obstacle != null)
                    _builder.Return(cell.Obstacle);
            }

            foreach (var cell in _altarCells)
            {
                if (cell.Altar != null)
                    _builder.Return(cell.Altar);
            }

            foreach (var cell in _cells.Values)
                _builder.Return(cell);
        }
    }
}