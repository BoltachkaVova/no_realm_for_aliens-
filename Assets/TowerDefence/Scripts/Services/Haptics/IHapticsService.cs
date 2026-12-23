namespace TowerDefence.Scripts.Services.Haptics
{
    public interface IHapticsService
    {
        public bool IsOn { get; }

        public void Play(HapticType type);
        public void Toggle(); 
    }
    
    public enum HapticType
    {
        Light,
        Medium,
        Heavy,
        Success,
        Failure
    }
}