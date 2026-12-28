using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Enemies
{
    [CreateAssetMenu(fileName = "Squad_", menuName = "Configs/Enemies/SquadConfig")]
    public class SquadConfig : ScriptableObject
    {
        public EnemySpawnSettings[] Enemies;
    }
}
