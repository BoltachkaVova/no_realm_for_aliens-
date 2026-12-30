using TowerDefence.Scripts.Game.Level.Experience;
using TowerDefence.Scripts.Services;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Boosters
{
    public class BoostersController
    {
        private readonly PauseService _pauseService;

        private int _pending;

        public bool IsChoosing => _pending > 0;

        public BoostersController(ExperienceController experience,
            PauseService pauseService)
        {
            _pauseService = pauseService;
            experience.LevelUp += OnLevelUp;
        }

        public void Complete()
        {
            if (!IsChoosing) return;

            _pending--;
            if (!IsChoosing) _pauseService.Resume();
        }

        public void Reset()
        {
            if (!IsChoosing) return;

            _pending = 0;
            _pauseService.Resume();
        }

        private void OnLevelUp(int level)
        {
            Debug.Log($"[Booster] Choose, level {level}");

            if (!IsChoosing) _pauseService.Pause();
            _pending++;
        }
    }
}