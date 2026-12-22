using Cysharp.Threading.Tasks;

namespace Puzzle.Core.Scripts.StateMachine.Tasks
{
    public interface IBootstrapTask
    {
        public bool IsCritical { get; }
        public UniTask Run();
    }
}