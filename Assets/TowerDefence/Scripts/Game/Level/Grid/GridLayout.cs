using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Grid
{
    public class GridLayout
    {
        private readonly Vector2 _cellSize;
        private readonly Vector2 _step;

        public Vector2 Size { get; }
        public Vector2 RootPosition { get; }
        public float Scale { get; }

        public GridLayout(
            GridSettings gridSettings,
            CellsViewSettings viewSettings,
            Rect bounds)
        {
            bounds.xMin += bounds.width * viewSettings.LeftPadding;
            _cellSize = viewSettings.CellSize;
            _step = _cellSize + viewSettings.Spacing;

            Size = CalculateSize(gridSettings);
            Scale = CalculateScale(viewSettings, bounds);
            RootPosition = CalculateRootPosition(bounds);
        }

        public Vector2Int GetGridPosition(Vector3 localPosition)
        {
            return new Vector2Int(
                Mathf.RoundToInt(localPosition.x / _step.x),
                Mathf.RoundToInt(-localPosition.y / _step.y));
        }
        
        public Vector3 GetLocalPosition(Vector2Int position)
        {
            return new Vector3(
                position.x * _step.x,
                -position.y * _step.y,
                0f);
        }

        private Vector2 CalculateSize(GridSettings settings)
        {
            var rows = settings.Rows.Length;
            var columns = 0;

            foreach (var row in settings.Rows)
            {
                columns = Mathf.Max(columns, row.Cells.Length);
            }

            return new Vector2(
                _cellSize.x + (columns - 1) * _step.x,
                _cellSize.y + (rows - 1) * _step.y);
        }

        private float CalculateScale(CellsViewSettings settings, Rect bounds)
        {
            var availableWidth = bounds.width * settings.MaxWidth;
            var availableHeight = bounds.height * settings.MaxHeight;

            var scaleX = availableWidth / Size.x;
            var scaleY = availableHeight / Size.y;

            return Mathf.Min(scaleX, scaleY, 1f);
        }

        private Vector2 CalculateRootPosition(Rect bounds)
        {
            var halfCell = _cellSize * (Scale * 0.5f);
            var halfHeight = Size.y * Scale * 0.5f;

            return new Vector2(
                bounds.xMin + halfCell.x,
                bounds.center.y + halfHeight - halfCell.y);
        }
    }
}