using System;
using TowerDefence.Scripts.Game.Configs.Progression;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Enemies
{
    [CreateAssetMenu(fileName = "Enemy_", menuName = "Configs/Enemies/EnemyConfig")]
    public class EnemyConfig : ProgressionConfig<EnemyLevel, EnemyStage>
    {
        [SerializeField] private AssetReferenceGameObject prefab;

        public AssetReferenceGameObject Prefab => prefab;
    }

    [Serializable]
    public class EnemyLevel
    {
        [Min(1)] public int HP = 100;
        [Min(1)] public int Damage = 10;

        [Min(0.1f)] public float AttackSpeed = 1f;
        [Min(0.1f)] public float AttackRange = 1f;
        [Min(0.1f)] public float MoveSpeed = 1f;
    }

    [Serializable]
    public class EnemyStage : BaseStage
    {
        public string Skin = "default";
    }
}