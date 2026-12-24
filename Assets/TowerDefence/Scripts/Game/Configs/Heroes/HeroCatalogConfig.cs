using TowerDefence.Scripts.Game.Configs.Catalogs;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Heroes
{
    [CreateAssetMenu(fileName = "HeroCatalogConfig",
        menuName = "Configs/Heroes/HeroCatalogConfig")]
    public class HeroCatalogConfig : Catalog<HeroConfig>
    {
        
    }
}