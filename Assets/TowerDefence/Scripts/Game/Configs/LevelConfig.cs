using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs
{
    [CreateAssetMenu(fileName = "Level_", menuName = "Configs/Levels/LevelConfig", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        [SerializeField] private LevelViewSettings levelViewSettings;
        [SerializeField] private GridSettings gridSettings = new GridSettings();

        public LevelViewSettings ViewSettings => levelViewSettings;
        public GridSettings GridSettings => gridSettings;
    }

    [Serializable]
    public class LevelViewSettings
    {
        public AssetReferenceGameObject levelPrefab;
        public CellsViewSettings cellsViewSettings;
    }

    [Serializable]
    public class CellsViewSettings
    {
        public Sprite Background;
        public Sprite Icon;
        
        [Header("Layout")]
        [Range(0f, 0.2f)] public float LeftPadding = 0.015f;
        public Vector2 CellSize = Vector2.one;
        public Vector2 Spacing;

        [Header("Screen Limits")]
        [Range(0.1f, 1f)] public float MaxWidth = 0.35f;
        [Range(0.1f, 1f)] public float MaxHeight = 0.9f;
    }
    
    [Serializable]
    public class GridSettings
    {
        public RowSettings[] Rows =
        {
            new RowSettings(), new RowSettings(), new RowSettings(),
            new RowSettings(), new RowSettings()
        };
    }

    [Serializable]
    public class RowSettings
    {
        public CellType[] Cells =
        {
            CellType.Altar, CellType.Hero, CellType.Hero, CellType.Hero, CellType.Hero
        };
    }
    
    public enum CellType
    {
        Empty,
        Hero,
        Altar,
        Blocked
    }
}
