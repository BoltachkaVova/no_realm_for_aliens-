using System;

namespace TowerDefence.Scripts.Game.Level.Rounds
{
    public class RoundsController
    {
        public int Round { get; private set; }
        public bool IsRunning { get; private set; }

        public event Action<int> RoundStarted;
        public event Action<int> RoundFinished;
        
        public void StartRound()
        {
            if (IsRunning) return;

            Round++;
            IsRunning = true;
            RoundStarted?.Invoke(Round);
        }

        public void FinishRound()
        {
            if (!IsRunning) return;

            IsRunning = false;
            RoundFinished?.Invoke(Round);
        }

        public void Reset()
        {
            Round = 0;
            IsRunning = false;
        }
    }
}