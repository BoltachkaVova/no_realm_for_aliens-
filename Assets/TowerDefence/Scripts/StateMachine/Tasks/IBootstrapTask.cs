using Cysharp.Threading.Tasks;

namespace TowerDefence.Scripts.StateMachine.Tasks
{
    public interface IBootstrapTask
    {
        public bool IsCritical { get; }
        public UniTask Run();
    }
}