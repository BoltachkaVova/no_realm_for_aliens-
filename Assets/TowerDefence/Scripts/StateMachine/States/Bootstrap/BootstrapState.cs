using System;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.StateMachine.Flows;
using TowerDefence.Scripts.StateMachine.Tasks;
using TowerDefence.Scripts.UI.Loading;
using UnityEngine;

namespace TowerDefence.Scripts.StateMachine.States.Bootstrap
{
    public class BootstrapState : IState
    {
        private const float TaskTimeout = 10f;
        
        private readonly IGameFlow _flow;
        private readonly LoadingWindow _loading;
        private readonly IBootstrapTask[] _bootstrapTasks;

        public BootstrapState(IGameFlow flow, 
            LoadingWindow loading, 
            params IBootstrapTask[] bootstrapTasks)
        {
            _flow = flow;
            _loading = loading;
            _bootstrapTasks = bootstrapTasks;
        }
        
        public async UniTask Enter()
        {
            _loading.Loading();

            foreach (var task in _bootstrapTasks)
            {
                try
                {
                    await task.Run().Timeout(TimeSpan.FromSeconds(TaskTimeout));
                }
                catch (Exception e) when (!task.IsCritical)
                {
                    Debug.LogWarning($"{task.GetType().Name} failed: {e.Message}");
                }
            }

            _flow.AfterBoot();
        }
        
        public UniTask Exit()
        {
            return UniTask.CompletedTask;
        }
    }
}