using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Levels
{
    [CreateAssetMenu(fileName = "Level_", menuName = "Configs/Levels/LevelConfig", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        [SerializeField] private LevelViewSettings levelViewSettings;
        [SerializeField] private GridSettings gridSettings = new GridSettings();
        [SerializeField] private BattleFieldSettings battleField = new BattleFieldSettings();
        [SerializeField] private RoundSettings[] rounds;
        [SerializeField, Min(1)] private int[] experienceLevels = { 30, 40 };

        public int[] ExperienceLevels => experienceLevels;
        public LevelViewSettings ViewSettings => levelViewSettings;
        public GridSettings GridSettings => gridSettings;
        public BattleFieldSettings BattleField => battleField;
        public RoundSettings[] Rounds => rounds;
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
        
        public AssetReferenceGameObject obstaclePrefab;
        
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
        public CellSettings[] Cells =
        {
            new CellSettings(CellType.Altar), new CellSettings(CellType.Hero),
            new CellSettings(CellType.Hero), new CellSettings(CellType.Hero),
            new CellSettings(CellType.Hero)
        };
    }

    [Serializable]
    public class CellSettings
    {
        public CellType Type;
        [Min(0)] public int BreakPrice;
        public string AltarId;
        [Min(1)] public int AltarLevel = 1;

        public bool HasAltar => Type == CellType.Altar && !string.IsNullOrEmpty(AltarId);

        public CellSettings() { }

        public CellSettings(CellType type)
        {
            Type = type;
        }
    }
    
    public enum CellType
    {
        Empty,
        Hero,
        Altar,
        Blocked
    }
}
