using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Services.SaveSystem;

namespace TowerDefence.Scripts.StateMachine.Tasks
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