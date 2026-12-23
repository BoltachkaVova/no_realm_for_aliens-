using System;
using TowerDefence.Scripts.Game.Level.Base;
using UnityEngine;

namespace TowerDefence.Scripts.Game
{
    public class InputController 
    {
        private readonly Camera _camera;

        private bool _isActive;

        public event Action<BasePoolObject> Select; // todo change

        public InputController()
        {
            _camera = Camera.main;
        }

        public void Initialize()
        {
           
        }
        
        public void Tick()
        {
            if (!_isActive) return;
        }

        public void Dispose()
        {
            
        }
    }
}