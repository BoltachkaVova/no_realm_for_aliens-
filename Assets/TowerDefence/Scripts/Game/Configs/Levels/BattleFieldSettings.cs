using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Levels
{
    [Serializable]
    public class BattleFieldSettings
    {
        public const float MinCellSize = 0.2f;

        public float Top = 3f;
        public float Bottom = -3f;
        [Min(MinCellSize)] public float CellSize = 0.6f;

        public int Rows => Mathf.Max(1, Mathf.FloorToInt((Top - Bottom) / CellSize + 0.001f));

        public float GetRowY(int row)
        {
            return (Top + Bottom) * 0.5f + ((Rows - 1) * 0.5f - row) * CellSize;
        }
    }
}
