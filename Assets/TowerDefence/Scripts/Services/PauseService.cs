using System;

namespace TowerDefence.Scripts.Services
{
    public class PauseService
    {
        private int _count;

        public bool IsPaused => _count > 0;
        public event Action<bool> PauseChanged;

        public void Pause()
        {
            if (_count++ == 0)
                PauseChanged?.Invoke(true);
        }

        public void Resume()
        {
            if (_count == 0) return;
            if (--_count == 0)
                PauseChanged?.Invoke(false);
        }

        public void Reset()
        {
            if (_count == 0) return;
            _count = 0;
            PauseChanged?.Invoke(false);
        }
    }
}