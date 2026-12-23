using Lofelt.NiceVibrations;
using TowerDefence.Scripts.Services.SaveSystem;

namespace TowerDefence.Scripts.Services.Haptics
{
    public class HapticsService : IHapticsService
    {
        private readonly ISaveSystem _saveSystem;

        public bool IsOn => _saveSystem.GetData.SettingsData.IsVibration;

        public HapticsService(ISaveSystem saveSystem)
        {
            _saveSystem = saveSystem;
        }

        public void Play(HapticType type)
        {
            if (!IsOn) return;
            HapticPatterns.PlayPreset(ToPreset(type));
        }

        public void Toggle()
        {
            var settings = _saveSystem.GetData.SettingsData;
            settings.IsVibration = !settings.IsVibration;
            
            _saveSystem.SaveData();
        }

        private static HapticPatterns.PresetType ToPreset(HapticType type) => type switch
        {
            HapticType.Light => HapticPatterns.PresetType.LightImpact,
            HapticType.Medium => HapticPatterns.PresetType.MediumImpact,
            HapticType.Heavy => HapticPatterns.PresetType.HeavyImpact,
            HapticType.Success => HapticPatterns.PresetType.Success,
            HapticType.Failure => HapticPatterns.PresetType.Failure,
            _ => HapticPatterns.PresetType.Selection
        };
    }
}