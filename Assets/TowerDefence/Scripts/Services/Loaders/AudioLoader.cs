using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Services.Configs;
using UnityEngine;

namespace TowerDefence.Scripts.Services.Loaders
{
    public class AudioLoader
    {
        private readonly AudioConfig _audioConfigs;

        private Dictionary<TypeSound, AudioAsset> _audioAssets
            = new Dictionary<TypeSound, AudioAsset>();

        public bool IsLoaded { get; private set; }

        public AudioLoader(AudioConfig audioConfigs)
        {
            _audioConfigs = audioConfigs;
        }

        public async UniTask Preload()
        {
            foreach (var audioSettings in _audioConfigs.Settings)
            {
                if (audioSettings.Priority > 1) continue;

                var handle = audioSettings.AssetReference.LoadAssetAsync();
                await handle.Task;
                var asset = new AudioAsset
                {
                    Clip = handle.Result,
                    Priority = audioSettings.Priority,
                    Volume = audioSettings.Volume
                };

                _audioAssets.Add(audioSettings.TypeSound, asset);
            }

            IsLoaded = true;
        }

        public async UniTask<AudioAsset> Get(TypeSound typeSound)
        {
            if (_audioAssets.TryGetValue(typeSound, out var audioAsset))
                return audioAsset;

            var asset = await LoadAsset(typeSound);
            return asset;
        }

        private async UniTask<AudioAsset> LoadAsset(TypeSound typeSound)
        {
            var settings = _audioConfigs.GetSettings(typeSound);
            if (settings == null) return null;
            var handle = settings.AssetReference.LoadAssetAsync();
            await handle.Task;

            var asset = new AudioAsset
            {
                Clip = handle.Result,
                Priority = settings.Priority,
                Volume = settings.Volume
            };

            _audioAssets.Add(settings.TypeSound, asset);
            return asset;
        }
    }

    public class AudioAsset
    {
        public AudioClip Clip { get; set; }
        public AsyncOperation Handle { get; set; }

        public float Volume { get; set; }
        public int Priority { get; set; }
    }
}