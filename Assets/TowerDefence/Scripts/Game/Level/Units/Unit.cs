using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Grid;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerDefence.Scripts.Game.Level.Units
{
    public abstract class Unit : BasePoolObject
    {
        private const float WaitDuration = 0.2f;
        private const float SortingPrecision = 100f;

        [SerializeField] protected UnitView unitView;
        [SerializeField] private HealthBar healthBar;
        [SerializeField] private SortingGroup sortingGroup;

        private BattleGrid _grid;
        private Vector2Int _cell;
        private float _waitTime;

        private int _maxHealth;
        private float _deathTime;

        public int Health { get; private set; }
        public bool IsAlive => Health > 0;
        public bool IsFinished => !IsAlive && _deathTime <= 0f;

        protected void SetupUnit(int maxHealth, string skin)
        {
            _maxHealth = maxHealth;
            Health = maxHealth;
            _deathTime = 0f;

            healthBar.ResetBar();
            unitView.SetSkin(skin);
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0) return;

            Health = Mathf.Max(0, Health - damage);

            if (IsAlive)
            {
                healthBar.SetProgress((float)Health / _maxHealth);
                unitView.PlayHit();
                return;
            }

            LeaveGrid();
            healthBar.Hide();
            _deathTime = unitView.PlayDeath();
        }

        public void Tick(float deltaTime)
        {
            if (IsAlive)
                OnTick(deltaTime);
            else
                _deathTime -= deltaTime;
        }

        public bool TryEnterGrid(BattleGrid grid)
        {
            if (!grid.TryGetFreeCell(transform.position, out var cell))
                return false;

            _grid = grid;
            _cell = cell;
            _waitTime = 0f;
            _grid.Occupy(_cell);
            UpdateSorting();
            return true;
        }

        private void LeaveGrid()
        {
            _grid?.Release(_cell);
            _grid = null;
        }

        protected void MoveTo(Vector3 target, float speed, float deltaTime)
        {
            _waitTime -= deltaTime;

            if (transform.position == _grid.GetWorldPosition(_cell) && !TryStep(target))
            {
                unitView.PlayIdle();
                return;
            }

            unitView.PlayWalk();
            transform.position = Vector3.MoveTowards(transform.position,
                _grid.GetWorldPosition(_cell), speed * deltaTime);
            UpdateSorting();
        }

        private bool TryStep(Vector3 target)
        {
            if (_waitTime > 0f) return false;

            if (!_grid.TryGetNextStep(_cell, _grid.GetCell(target), out var next))
            {
                _waitTime = WaitDuration;
                return false;
            }

            _grid.Release(_cell);
            _cell = next;
            _grid.Occupy(_cell);
            return true;
        }

        private void UpdateSorting()
        {
            sortingGroup.sortingOrder = 
                Mathf.RoundToInt(-transform.position.y * SortingPrecision);
        }

        protected abstract void OnTick(float deltaTime);

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (_grid == null) return;

            var cell = _grid.GetWorldPosition(_cell);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, cell);
            Gizmos.DrawSphere(cell, _grid.CellSize * 0.1f);
        }
#endif
    }
}