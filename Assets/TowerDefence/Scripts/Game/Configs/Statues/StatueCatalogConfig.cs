using TowerDefence.Scripts.Game.Configs.Catalogs;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Statues
{
    [CreateAssetMenu(fileName = "StatueCatalogConfig", 
        menuName = "Configs/Statues/StatueCatalogConfig")]
    public class StatueCatalogConfig : Catalog<StatueConfig>
    {
        
    }
}