using System;
using TowerDefence.Scripts.Game.Configs.Progression;
using TowerDefence.Scripts.Game.Configs.Units;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Heroes
{
    [CreateAssetMenu(fileName = "Hero_",
        menuName = "Configs/Heroes/HeroConfig")]
    public class HeroConfig : ProgressionConfig<HeroLevel, HeroStage>
    {
        [SerializeField] private AssetReferenceGameObject prefab;
        [SerializeField] private AttackConfig attack;

        public AttackConfig Attack => attack;
        public AssetReferenceGameObject Prefab => prefab;
    }

    [Serializable]
    public class HeroLevel : UnitLevel
    { }

    [Serializable]
    public class HeroStage : BaseStage
    {
        public string Skin;
    }
    
}