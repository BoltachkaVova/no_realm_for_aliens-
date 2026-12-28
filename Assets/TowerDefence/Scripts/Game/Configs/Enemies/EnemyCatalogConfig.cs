using TowerDefence.Scripts.Game.Configs.Catalogs;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Enemies
{
    [CreateAssetMenu(fileName = "EnemyCatalogConfig",
        menuName = "Configs/Enemies/EnemyCatalogConfig")]
    public class EnemyCatalogConfig : Catalog<EnemyConfig> { }
}