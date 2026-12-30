using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs.Units;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Level.Projectiles;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerDefence.Scripts.Game.Level.Units
{
    public abstract class Unit : BasePoolObject, ITarget
    {
        private const float WaitDuration = 0.2f;
        private const float SortingPrecision = 100f;

        [SerializeField] protected UnitView unitView;
        [SerializeField] private HealthBar healthBar;
        [SerializeField] private SortingGroup sortingGroup;
        [SerializeField, Min(0f)] private float aimHeight = 0.4f;
        [SerializeField] private Transform firePoint;

        private AttackConfig _attack;
        private UnitLevel _level;
        private ITarget _target;

        private BattleGrid _grid;
        private ProjectilesController _projectiles;

        private Vector2Int _cell;

        private float _waitTime;
        private float _deathTime;
        private float _attackTime;

        private Vector2Int AttackArea => new Vector2Int(
            Mathf.FloorToInt(_level.AttackRange), _level.AttackRows);

        protected abstract Vector3 IdlePosition { get; }

        public abstract Team Team { get; }
        public Vector2Int Cell => _cell;
        public Vector3 Position => transform.position;
        public Vector3 AimPosition => transform.position + Vector3.up * aimHeight;

        public int Health { get; private set; }

        public bool IsAlive => Health > 0;
        public bool IsFinished => !IsAlive && _deathTime <= 0f;

        protected void SetupUnit(UnitLevel level, string skin, AttackConfig attack)
        {
            _attack = attack;
            _level = level;
            _target = null;
            _attackTime = 0f;
            _deathTime = 0f;
            Health = level.HP;

            healthBar.ResetBar();
            unitView.SetSkin(skin);
            unitView.Subscribe(OnHit);
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0) return;

            Health = Mathf.Max(0, Health - damage);

            if (IsAlive)
            {
                healthBar.SetProgress((float)Health / _level.HP);
                unitView.PlayHit();
                return;
            }

            LeaveGrid();
            healthBar.Hide();
            _deathTime = unitView.PlayDeath();
        }

        public void Tick(float deltaTime)
        {
            unitView.Tick(deltaTime);
            
            if (!IsAlive)
            {
                _deathTime -= deltaTime;
                return;
            }

            _attackTime -= deltaTime;
            if (_attackTime > 0f) return;

            _target = _grid.FindNearest(this);

            if (_target == null)
            {
                MoveTo(_grid.GetCell(IdlePosition), Vector2Int.zero, deltaTime);
            }
            else if (CanAttack())
            {
                Attack();
            }
            else
            {
                MoveTo(_target.Cell, AttackArea, deltaTime);
            }
        }

        public bool TryEnterGrid(BattleGrid grid, ProjectilesController projectiles)
        {
            if (!grid.TryGetFreeCell(transform.position, out var cell))
                return false;

            _projectiles = projectiles;
            _grid = grid;
            _cell = cell;
            _waitTime = 0f;

            _grid.Occupy(_cell);
            _grid.Add(this);

            UpdateSorting();
            return true;
        }

        private void LeaveGrid()
        {
            if (_grid == null) return;

            _grid.Release(_cell);
            _grid.Remove(this);
            _grid = null;
        }

        private void MoveTo(Vector2Int target, Vector2Int attackArea, float deltaTime)
        {
            _waitTime -= deltaTime;

            if (transform.position == _grid.GetWorldPosition(_cell)
                && !TryStep(target, attackArea))
            {
                unitView.LookAt(GetIdleDirection());
                unitView.PlayIdle();
                return;
            }

            var position = _grid.GetWorldPosition(_cell);
            unitView.PlayWalk();
            var positionUnit = transform.position;

            unitView.LookAt(position.x - positionUnit.x);
            positionUnit = Vector3.MoveTowards(positionUnit,
                position, _level.MoveSpeed * deltaTime);
            transform.position = positionUnit;
            UpdateSorting();
        }

        private float GetIdleDirection()
        {
            if (_target != null)
                return _target.Position.x - transform.position.x;

            return Team == Team.Hero ? 1f : -1f;
        }

        private bool TryStep(Vector2Int target, Vector2Int attackArea)
        {
            if (_waitTime > 0f) return false;

            if (!_grid.TryGetNextStep(_cell, target, attackArea, out var next))
            {
                _waitTime = WaitDuration;
                return false;
            }

            _grid.Release(_cell);
            _cell = next;
            _grid.Occupy(_cell);
            return true;
        }

        private void OnHit()
        {
            if (!IsAlive || _target == null || !_target.IsAlive) return;

            if (_attack.Type == AttackType.Ranged)
                _projectiles.Launch(_attack, firePoint.position, _target, _level.Damage).Forget();
            else
                _target.TakeDamage(_level.Damage);
        }

        private bool CanAttack()
        {
            if (transform.position != _grid.GetWorldPosition(_cell)
                || !_grid.IsVisible(transform.position)) return false;

            return BattleGrid.IsInAttackArea(_cell, _target.Cell, AttackArea);
        }

        private void Attack()
        {
            _attackTime = 1f / _level.AttackSpeed;
            unitView.LookAt(_target.Position.x - transform.position.x);
            unitView.PlayAttack(_attackTime);
        }

        private void UpdateSorting()
        {
            sortingGroup.sortingOrder =
                Mathf.RoundToInt(-transform.position.y * SortingPrecision);
        }

        public override void ReturnToPool()
        {
            LeaveGrid();
            unitView.Unsubscribe();
            base.ReturnToPool();
        }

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