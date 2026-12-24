using System;
using TowerDefence.Scripts.Game.Configs.Catalogs;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Altar
{
    [CreateAssetMenu(fileName = "Altar_", menuName = "Configs/Altars/AltarConfig")]
    public class AltarConfig : EntityConfig
    {
        [SerializeField] private AltarLevel[] levels;

        public int MaxLevel => levels.Length;
        public AltarLevel GetLevel(int level) => levels[level - 1];
    }

    [Serializable]
    public class AltarLevel
    {
        public AssetReferenceGameObject Prefab;
        public EnergyRay[] Rays;
    }

    [Serializable]
    public class EnergyRay
    {
        public Vector2Int StartOffset = Vector2Int.zero;
        public EnergyDirection Direction;
        [Min(0f)] public float EnergyPerSecond = 1f;
    }

    public enum EnergyDirection
    {
        Right,
        UpRight,
        DownRight,
        All
    }
}