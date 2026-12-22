using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Services.Audio;

namespace Puzzle.Core.Scripts.StateMachine.Tasks
{
    public class AudioLoadTask : IBootstrapTask
    {
        private readonly IAudioService _audio;
        public bool IsCritical { get; } = false;

        public AudioLoadTask(IAudioService audio)
        {
            _audio = audio;
        }
        
        public UniTask Run()
        {
            return _audio.Initialize();
        }
    }
}