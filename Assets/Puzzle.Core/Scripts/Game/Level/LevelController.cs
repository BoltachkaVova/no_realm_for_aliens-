using System;
using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Data.Level;
using UnityEngine;

namespace Puzzle.Core.Scripts.Game.Level
{
    public class LevelController
    {
        private readonly Builder.Builder _builder;
        private readonly Transform _levelRoot;

        private LevelData _levelData;
        

        public event Action LoseLevel;
        public event Action WinLevel;

        public LevelController(Builder.Builder builder,
            Transform levelRoot)
        {
            _builder = builder;
            _levelRoot = levelRoot;
        }
        
        public async UniTask SetupLevel(LevelData levelData)
        {
            _levelData = levelData;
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