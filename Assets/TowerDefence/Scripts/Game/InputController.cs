using System;
using System.Collections.Generic;
using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Grid;
using TowerDefence.Scripts.Game.Loop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TowerDefence.Scripts.Game
{
    public class InputController  : ITickable
    {
        private readonly Camera _camera;
        private readonly GridController _grid;

        private bool _isPause;
        
        private readonly List<RaycastResult> _hits = new List<RaycastResult>();

        public event Action<BaseCell> CellClicked;

        public InputController(Camera camera, 
            GridController grid)
        {
            _camera = camera;
            _grid = grid;
        }
        public void Pause(bool isOn) => _isPause = isOn;
        
        public void Tick(float deltaTime)
        {
            if(_isPause) return;
            
            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            var screen = pointer.position.ReadValue();
            if (IsOverUI(screen)) return;

            if (_grid.TryGetCellAt(_camera.ScreenToWorldPoint(screen), out var cell))
                CellClicked?.Invoke(cell);
        }
      
        
        private bool IsOverUI(Vector2 screen)
        {
            var data = new PointerEventData(EventSystem.current) { position = screen };
            EventSystem.current.RaycastAll(data, _hits);
            return _hits.Count > 0;
        }

       
    }
}