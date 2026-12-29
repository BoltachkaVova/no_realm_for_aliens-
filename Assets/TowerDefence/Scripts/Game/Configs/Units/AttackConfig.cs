using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Units
{
    [Serializable]
    public class AttackConfig
    {
        public AttackType Type;
        public AssetReferenceGameObject ProjectilePrefab;
        [Min(0.1f)] public float ProjectileSpeed = 10f;
    }
    
    public enum AttackType
    {
        Melee,
        Ranged
    }

}