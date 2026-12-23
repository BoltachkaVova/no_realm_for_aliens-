using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.StateMachine.States;
using UnityEngine;

namespace TowerDefence.Scripts.StateMachine
{
    public class StateMachine
    {
        private readonly Dictionary<Type, IExitableState> _states
            = new Dictionary<Type, IExitableState>();
        
        private readonly Queue<Func<UniTask>> _transitions
            = new Queue<Func<UniTask>>();

        private IExitableState _current;
        private bool _isProcessing;

        public event Action<IExitableState> StateChanged;
        
        public void Register<TState>(TState state) where TState : class, IExitableState
            => _states[typeof(TState)] = state;

        public void Enter<TState>() where TState : class, IState
            => Schedule(() => Switch<TState>(state => state.Enter()));

        public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadState<TPayload>
            => Schedule(() => Switch<TState>(state => state.Enter(payload)));

        public void Tick()
        {
            (_current as ITickableState)?.Tick();
        }

        public void LateTick()
        {
            (_current as ILateTickableState)?.LateTick();
        }
        
        private void Schedule(Func<UniTask> transition)
        {
            _transitions.Enqueue(transition);
            if (!_isProcessing)
                Process().Forget();
        }

        private async UniTaskVoid Process()
        {
            _isProcessing = true;
            while (_transitions.Count > 0)
            {
                try
                {
                    await _transitions.Dequeue().Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            _isProcessing = false;
        }

        private async UniTask Switch<TState>(Func<TState,
            UniTask> enter) where TState : class, IExitableState
        {
            if (!_states.TryGetValue(typeof(TState), out var next))
                throw new InvalidOperationException($"State {typeof(TState).Name} not registered");

            if (_current != null)
                await _current.Exit();

            _current = next;
            StateChanged?.Invoke(next);
            await enter((TState)next);
        }
    }
}