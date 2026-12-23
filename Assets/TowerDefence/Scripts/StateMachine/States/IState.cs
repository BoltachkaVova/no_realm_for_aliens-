using Cysharp.Threading.Tasks;

namespace TowerDefence.Scripts.StateMachine.States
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
    
    public interface ILateTickableState
    {
        public void LateTick();
    }
    
    public interface IPayloadState<in TPayload> : IExitableState
    {
        public UniTask Enter(TPayload isWin);
    }
}