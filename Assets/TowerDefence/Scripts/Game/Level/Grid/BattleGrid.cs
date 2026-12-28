using System.Collections.Generic;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Grid
{
    public class BattleGrid
    {
        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(-1, 0), new Vector2Int(1, 0),
            new Vector2Int(0, -1), new Vector2Int(0, 1),
            new Vector2Int(-1, -1), new Vector2Int(-1, 1),
            new Vector2Int(1, -1), new Vector2Int(1, 1)
        };

        private readonly Queue<Vector2Int> _queue = new Queue<Vector2Int>();

        private BattleFieldSettings _settings;
        private float _left;
        private int _columns;
        private int _rows;

        private bool[,] _occupied;
        private bool[,] _visited;
        private Vector2Int[,] _previous;

        public bool IsReady => _occupied != null;
        public int Columns => _columns;
        public int Rows => _rows;
        public float CellSize => _settings.CellSize;

        public void Setup(BattleFieldSettings settings, float left, float right)
        {
            _settings = settings;
            _left = left;
            _rows = settings.Rows;
            _columns = Mathf.Max(1, Mathf.CeilToInt((right - left) / settings.CellSize));

            _occupied = new bool[_columns, _rows];
            _visited = new bool[_columns, _rows];
            _previous = new Vector2Int[_columns, _rows];
        }

        public Vector3 GetWorldPosition(Vector2Int cell)
        {
            return new Vector3(
                _left + (cell.x + 0.5f) * _settings.CellSize,
                _settings.GetRowY(cell.y), 0f);
        }

        public Vector2Int GetCell(Vector3 position)
        {
            var column = Mathf.FloorToInt((position.x - _left) / _settings.CellSize);
            var row = Mathf.RoundToInt((_settings.GetRowY(0) - position.y) / _settings.CellSize);

            return new Vector2Int(
                Mathf.Clamp(column, 0, _columns - 1),
                Mathf.Clamp(row, 0, _rows - 1));
        }

        public bool IsOccupied(Vector2Int cell) => _occupied[cell.x, cell.y];
        public void Occupy(Vector2Int cell) => _occupied[cell.x, cell.y] = true;
        public void Release(Vector2Int cell) => _occupied[cell.x, cell.y] = false;

        public bool TryGetFreeCell(Vector3 position, out Vector2Int cell)
        {
            cell = default;
            var target = GetCell(position);
            var bestDistance = int.MaxValue;

            for (var x = 0; x < _columns; x++)
            for (var y = 0; y < _rows; y++)
            {
                if (_occupied[x, y]) continue;

                var current = new Vector2Int(x, y);
                var distance = (current - target).sqrMagnitude;
                if (distance >= bestDistance) continue;

                bestDistance = distance;
                cell = current;
            }

            return bestDistance != int.MaxValue;
        }

        public bool TryGetNextStep(Vector2Int from, Vector2Int target, out Vector2Int next)
        {
            System.Array.Clear(_visited, 0, _visited.Length);
            _queue.Clear();
            _queue.Enqueue(from);
            _visited[from.x, from.y] = true;

            var best = from;
            var bestDistance = (from - target).sqrMagnitude;

            while (_queue.Count > 0 && bestDistance > 0)
            {
                var current = _queue.Dequeue();

                foreach (var direction in Directions)
                {
                    var cell = current + direction;
                    if (!IsFree(cell) || _visited[cell.x, cell.y]) continue;
                    if (direction.x != 0 && direction.y != 0
                                         && (!IsFree(new Vector2Int(cell.x, current.y))
                                             || !IsFree(new Vector2Int(current.x, cell.y)))) continue;

                    _visited[cell.x, cell.y] = true;
                    _previous[cell.x, cell.y] = current;
                    _queue.Enqueue(cell);

                    var distance = (cell - target).sqrMagnitude;
                    if (distance >= bestDistance) continue;

                    bestDistance = distance;
                    best = cell;
                }
            }

            next = best;
            if (best == from) return false;

            while (_previous[next.x, next.y] != from)
                next = _previous[next.x, next.y];

            return true;
        }

        private bool IsFree(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < _columns
                               && cell.y >= 0 && cell.y < _rows
                               && !_occupied[cell.x, cell.y];
        }
    }
}