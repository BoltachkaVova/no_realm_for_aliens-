using System.Collections.Generic;

namespace TowerDefence.Scripts.Game.Loop
{
    public class GameLoop
    {
        private readonly List<ITickable> _ticks = new List<ITickable>();
        private readonly List<ILateTickable> _lateTicks = new List<ILateTickable>();

        private int _tickIndex;
        private int _lateTickIndex;

        public void Add(object item)
        {
            if (item is ITickable t && !_ticks.Contains(t)) _ticks.Add(t);
            if (item is ILateTickable l && !_lateTicks.Contains(l)) _lateTicks.Add(l);
        }

        public void Remove(object item)
        {
            if (item is ITickable t) RemoveItem(_ticks, t, ref _tickIndex);
            if (item is ILateTickable l) RemoveItem(_lateTicks, l, ref _lateTickIndex);
        }

        public void Clear()
        {
            _ticks.Clear();
            _lateTicks.Clear();
            _tickIndex = -1;
            _lateTickIndex = -1;
        }

        public void Tick(float deltaTime)
        {
            for (_tickIndex = 0; _tickIndex < _ticks.Count; _tickIndex++)
                _ticks[_tickIndex].Tick(deltaTime);
        }

        public void LateTick(float deltaTime)
        {
            for (_lateTickIndex = 0; _lateTickIndex < _lateTicks.Count; _lateTickIndex++)
                _lateTicks[_lateTickIndex].LateTick(deltaTime);
        }

        private static void RemoveItem<T>(IList<T> items, T item, ref int currentIndex)
        {
            var index = items.IndexOf(item);
            if (index < 0) return;

            items.RemoveAt(index);
            if (index <= currentIndex) currentIndex--;
        }
    }
}
