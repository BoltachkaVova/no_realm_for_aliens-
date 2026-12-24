using System;
using TowerDefence.Scripts.Game.Configs.Catalogs;
using TowerDefence.Scripts.Game.Configs.Progression;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Heroes
{
    [CreateAssetMenu(fileName = "Hero_",
        menuName = "Configs/Heroes/HeroConfig")]
    public class HeroConfig : ProgressionConfig<HeroLevel, HeroStage>
    {
        [SerializeField] private AssetReferenceGameObject prefab;

        public AssetReferenceGameObject Prefab => prefab;
    }

    [Serializable]
    public class HeroLevel
    {
        [Min(1)] public int HP = 100;
        [Min(1)] public int Damage = 10;

        [Min(0.1f)] public float AttackSpeed = 1f;
        [Min(0.1f)] public float AttackRange = 1f;
        [Min(0.1f)] public float MoveSpeed = 1f;
    }

    [Serializable]
    public class HeroStage : BaseStage
    {
        public string Skin;
    }
}