using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level
{
    public class LevelController
    {
        private readonly Builder.Builder _builder;
        private readonly Transform _levelRoot;

        private LevelConfig _levelConfig;
        

        public event Action LoseLevel;
        public event Action WinLevel;

        public LevelController(Builder.Builder builder,
            Transform levelRoot)
        {
            _builder = builder;
            _levelRoot = levelRoot;
        }
        
        public async UniTask SetupLevel(LevelConfig levelConfig)
        {
            _levelConfig = levelConfig;
            await UniTask.WaitForSeconds(1);
            Debug.Log("Level Setup Complete!");
        }

        public async UniTask RestartLevel()
        {
            await UniTask.WaitForSeconds(1);
            Debug.Log("Level Restart Complete!");
        }
    }
}