using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Levels
{
    [Serializable]
    public class RoundSettings
    {
        public WaveSettings[] Waves;
    }

    [Serializable]
    public class WaveSettings
    {
        public bool WaitForClear;
        [Min(0f)] public float Delay;
        [Min(0.1f)] public float ColumnInterval = 1f;
        [Min(0)] public int Rows;
        public EnemySpawnSettings[] Enemies;
    }

    [Serializable]
    public class EnemySpawnSettings
    {
        public string EnemyId;
        [Min(1)] public int Level = 1;
        public Vector2Int Position;
    }
}
