using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Level.Grid;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Base
{
    public abstract class BaseLevelView : MonoBehaviour
    {
        [SerializeField] private Transform cellsRoot;

        private BattleGrid _battleGrid;

        public Transform CellsRoot => cellsRoot;

        public void SetBattleGrid(BattleGrid battleGrid) => _battleGrid = battleGrid;

        public virtual UniTask Initialize() => UniTask.CompletedTask;
        public virtual UniTask PlayIntro() => UniTask.CompletedTask;
        public virtual UniTask PlayOutro() => UniTask.CompletedTask;
        public virtual UniTask PlayStageTransition(int stage) => UniTask.CompletedTask;
        public virtual UniTask ResetView() => UniTask.CompletedTask;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (_battleGrid == null || !_battleGrid.IsReady) return;

            var size = new Vector3(_battleGrid.CellSize, _battleGrid.CellSize, 0f);

            for (var x = 0; x < _battleGrid.Columns; x++)
            for (var y = 0; y < _battleGrid.Rows; y++)
            {
                var cell = new Vector2Int(x, y);
                var position = _battleGrid.GetWorldPosition(cell);

                Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
                Gizmos.DrawWireCube(position, size);

                if (!_battleGrid.IsOccupied(cell)) continue;

                Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.45f);
                Gizmos.DrawCube(position, size * 0.9f);
            }
        }
#endif
    }
}