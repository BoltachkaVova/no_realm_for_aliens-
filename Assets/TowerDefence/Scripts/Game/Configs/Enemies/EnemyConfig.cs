using System;
using TowerDefence.Scripts.Game.Configs.Progression;
using TowerDefence.Scripts.Game.Configs.Units;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Enemies
{
    [CreateAssetMenu(fileName = "Enemy_", menuName = "Configs/Enemies/EnemyConfig")]
    public class EnemyConfig : ProgressionConfig<EnemyLevel, EnemyStage>
    {
        [SerializeField] private AssetReferenceGameObject prefab;
        [SerializeField] private AttackConfig attack;

        public AttackConfig Attack => attack;
        public AssetReferenceGameObject Prefab => prefab;
    }

    [Serializable]
    public class EnemyLevel : UnitLevel { }

    [Serializable]
    public class EnemyStage : BaseStage
    {
        public string Skin = "default";
    }
}