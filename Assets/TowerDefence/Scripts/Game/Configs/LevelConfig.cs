using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs
{
    [CreateAssetMenu(fileName = "Level_", menuName = "Configs/Levels/LevelConfig", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        [Min(0)] [SerializeField] private int score;

        public int Score => score;
    }
}
