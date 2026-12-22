using Cysharp.Threading.Tasks;

namespace Puzzle.Core.Scripts.StateMachine.States
{
    public interface IState : IExitableState
    {
        public UniTask Enter();
    }
    
    public interface IExitableState
    {
       public UniTask Exit();
    }
    
    public interface ITickableState
    {
        public void Tick();
    }
    
    public interface IPayloadState<in TPayload> : IExitableState
    {
        public UniTask Enter(TPayload isWin);
    }
}