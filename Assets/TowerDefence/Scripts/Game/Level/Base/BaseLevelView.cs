using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Base
{
    public abstract class BaseLevelView : MonoBehaviour
    {
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Transform cellsRoot;

        public Transform CellsRoot => cellsRoot;
        public IReadOnlyList<Transform> SpawnPoints => spawnPoints;

        public virtual UniTask Initialize() => UniTask.CompletedTask;
        public virtual UniTask PlayIntro() => UniTask.CompletedTask;
        public virtual UniTask PlayOutro() => UniTask.CompletedTask;
        public virtual UniTask PlayStageTransition(int stage) => UniTask.CompletedTask;
        public virtual UniTask ResetView() => UniTask.CompletedTask;
    }
}