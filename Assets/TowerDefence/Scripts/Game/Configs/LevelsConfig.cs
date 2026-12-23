using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs
{
    [CreateAssetMenu(fileName = "LevelsConfig", menuName = "Configs/Levels/LevelsConfig", order = 1)]
    public class LevelsConfig : ScriptableObject
    {
        [SerializeField] private List<AssetReferenceT<LevelConfig>> levels
            = new List<AssetReferenceT<LevelConfig>>();

        public int Count => levels.Count;

        public AssetReferenceT<LevelConfig> GetLevel(int number)
        {
            return number >= 1 && number <= levels.Count ? levels[number - 1] : null;
        }
    }
}
