using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Services.Configs;

namespace TowerDefence.Scripts.Services.Audio
{
    public interface IAudioService
    {
        public bool IsMusicOn { get; }
        public bool IsSoundOn { get; }

        public UniTask Initialize();
        public void PlaySound(TypeSound sound);
        public void ToggleMusic();
        public void ToggleSound();
    }
}