using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Puzzle.Core.Scripts.Configs
{
    [CreateAssetMenu(fileName = "AudioConfig", menuName = "Configs/Audio/AudioConfig", order = 0)]
    public class AudioConfig : ScriptableObject
    {
        [SerializeField] private List<AudioSettings> audioSettings;

        public List<AudioSettings> Settings => audioSettings;

        public AudioSettings GetSettings(TypeSound typeSound)
        {
            return audioSettings.FirstOrDefault(o => o.TypeSound == typeSound);
        }
    }
    
    [Serializable]
    public class AudioSettings
    {
        [Range(0, 1)]
        public float Volume;
        public TypeSound TypeSound;
        public AssetReferenceT<AudioClip> AssetReference;
        public int Priority;
    }


    public enum TypeSound
    {
        None,
        Bg,
        CoinBag,
        CoinAdd,
        ButtonClick,
        NewFeature,
        Win,
        Move,
        Merge,
        Lose
    }
}