using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Services.Configs;
using TowerDefence.Scripts.Services.Loaders;
using TowerDefence.Scripts.Services.SaveSystem;
using UnityEngine;

namespace TowerDefence.Scripts.Services.Audio
{
    public class AudioService : IAudioService
    {
        private readonly ISaveSystem _saveSystem;
        private readonly AudioLoader _loader;
        private readonly AudioSource _music;
        private readonly AudioSource _sounds;

        public bool IsMusicOn => _saveSystem.GetData
            .SettingsData.IsMusic;
        public bool IsSoundOn => _saveSystem.GetData
            .SettingsData.IsSound;

        public AudioService(ISaveSystem saveSystem, AudioConfig config,
            AudioSource music, AudioSource sounds)
        {
            _saveSystem = saveSystem;
            _loader = new AudioLoader(config);
            _music = music;
            _sounds = sounds;
        }


        public async UniTask Initialize()
        {
            await _loader.Preload();

            var bg = await _loader.Get(TypeSound.Bg);
            if (bg == null) return;

            _music.clip = bg.Clip;
            _music.volume = bg.Volume;
            _music.loop = true;

            if (IsMusicOn) _music.Play();
        }

        public async void PlaySound(TypeSound sound)
        {
            if (!IsSoundOn) return;

            var asset = await _loader.Get(sound);
            if (asset == null) return;

            _sounds.PlayOneShot(asset.Clip, asset.Volume);
        }

        public void ToggleMusic()
        {
            var settings = _saveSystem.GetData.SettingsData;
            settings.IsMusic = !settings.IsMusic;
            _saveSystem.SaveData();

            if (settings.IsMusic) _music.Play();
            else _music.Stop();
        }

        public void ToggleSound()
        {
            var settings = _saveSystem.GetData.SettingsData;
            settings.IsSound = !settings.IsSound;
            _saveSystem.SaveData();
        }
    }
}