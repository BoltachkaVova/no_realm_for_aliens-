using System;
using TowerDefence.Scripts.Game.Configs.Catalogs;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Statues
{
    [CreateAssetMenu(fileName = "Statue_", menuName = "Configs/Statues/StatueConfig")]
    public class StatueConfig : EntityConfig
    {
        [SerializeField] private StatueLevel[] levels;

        public int MaxLevel => levels.Length;
        public StatueLevel GetLevel(int level) => levels[level - 1];
    }
    
    [Serializable]
    public class StatueLevel
    {
        public AssetReferenceGameObject Prefab;
        [Min(0.1f)] public float EnergyToSpawn = 10f;
    }
}