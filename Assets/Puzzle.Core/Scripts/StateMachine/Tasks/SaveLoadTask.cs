using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Services.SaveSystem;

namespace Puzzle.Core.Scripts.StateMachine.Tasks
{
    public class SaveLoadTask : IBootstrapTask
    {
        private readonly ISaveSystem _saveSystem;
        public bool IsCritical { get; } = true;

        public SaveLoadTask(ISaveSystem saveSystem)
        {
            _saveSystem = saveSystem;
        }

        public UniTask Run()
        {
            return _saveSystem.Initialized();
        }
    }
}