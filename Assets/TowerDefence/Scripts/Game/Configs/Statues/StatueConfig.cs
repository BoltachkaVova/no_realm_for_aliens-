using System;
using TowerDefence.Scripts.Game.Configs.Catalogs;
using TowerDefence.Scripts.Game.Configs.Heroes;
using TowerDefence.Scripts.Game.Configs.Progression;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Statues
{
    [CreateAssetMenu(fileName = "Statue_",
        menuName = "Configs/Statues/StatueConfig")]
    public class StatueConfig : ProgressionConfig<StatueLevel, StatueStage>
    {
        [SerializeField] private AssetReferenceGameObject prefab;
        [SerializeField] private string heroId;

        public AssetReferenceGameObject Prefab => prefab;
        public string HeroId => heroId;
    }

    [Serializable]
    public class StatueLevel
    {
        [Min(1)] public int HP = 100;
        [Min(0.1f)] public float EnergyToSpawn = 100f;
    }

    [Serializable]
    public class StatueStage : BaseStage
    {
        public Sprite View;
    }
}