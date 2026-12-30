using System;
using System.Linq;
using Spine.Unity;
using TowerDefence.Scripts.Editor.Levels;
using TowerDefence.Scripts.Editor.Progression;
using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Configs.Heroes;
using TowerDefence.Scripts.Game.Configs.Units;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Units
{
    [CustomEditor(typeof(HeroConfig))]
    public class HeroConfigEditor : UnitConfigEditor
    {
        protected override GameObject Prefab => ((HeroConfig)target).Prefab?.editorAsset;
    }

    [CustomEditor(typeof(EnemyConfig))]
    public class EnemyConfigEditor : UnitConfigEditor
    {
        protected override GameObject Prefab => ((EnemyConfig)target).Prefab?.editorAsset;
    }

    public abstract class UnitConfigEditor : ProgressionConfigEditor
    {
        private const float AreaCellSize = 24f;
        private const int AreaMargin = 1;
        private const string SkinField = "Skin";

        private static readonly Column PowerColumn = new Column(null, "Power",
            "Square root of DPS x HP, and growth from the previous level", 1.6f);

        private static readonly Column[] UnitColumns =
        {
            new Column(nameof(UnitLevel.HP), "HP", "Health"),
            new Column(nameof(UnitLevel.Damage), "Damage", "Damage per hit"),
            new Column(nameof(UnitLevel.AttackSpeed), "Speed", "Attacks per second"),
            new Column(null, "DPS", "Damage per second: Damage x Speed"),
            PowerColumn,
            new Column(nameof(UnitLevel.AttackRange), "Range", "Attack distance to the side, in cells"),
            new Column(nameof(UnitLevel.AttackRows), "Rows", "Attack distance up and down, in cells"),
            new Column(nameof(UnitLevel.MoveSpeed), "Move", "Move speed, units per second")
        };

        private static readonly Color AreaCellColor = new Color(.5f, .5f, .5f, .18f);
        private static readonly Color AttackColor = new Color(.9f, .3f, .25f, .75f);
        private static readonly Color UnitColor = new Color(.25f, .58f, .85f);

        private SerializedProperty _id;
        private SerializedProperty _prefab;
        private SerializedProperty _attack;
        private string[] _skins;

        protected abstract GameObject Prefab { get; }
        protected override Column[] Columns => UnitColumns;
        protected override bool CanSelectLevel => true;

        protected override void OnEnable()
        {
            base.OnEnable();
            _id = serializedObject.FindProperty("id");
            _prefab = serializedObject.FindProperty("prefab");
            _attack = serializedObject.FindProperty("attack");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _skins = GetSkins();

            EditorGUILayout.PropertyField(_id);
            EditorGUILayout.PropertyField(_prefab);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Attack", EditorStyles.boldLabel);
            DrawAttack();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Levels", EditorStyles.boldLabel);
            DrawLevels();
            DrawWeakLevels("Power", GetPowerValue);

            if (Levels.arraySize > 0 && InspectorSection.Draw("Attack Area"))
                DrawAttackArea();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Stages", EditorStyles.boldLabel);
            DrawStages();
            DrawProblem();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawAttack()
        {
            var type = _attack.FindPropertyRelative(nameof(AttackConfig.Type));

            EditorGUI.BeginChangeCheck();
            int selected = GUILayout.Toolbar(type.enumValueIndex, type.enumDisplayNames);
            if (EditorGUI.EndChangeCheck())
                type.enumValueIndex = selected;

            if (type.intValue != (int)AttackType.Ranged) return;

            var projectile = _attack.FindPropertyRelative(nameof(AttackConfig.ProjectilePrefab));
            EditorGUILayout.PropertyField(projectile, new GUIContent("Projectile"));
            EditorGUILayout.PropertyField(
                _attack.FindPropertyRelative(nameof(AttackConfig.ProjectileSpeed)),
                new GUIContent("Projectile Speed", "Units per second"));

            if (string.IsNullOrEmpty(projectile.FindPropertyRelative("m_AssetGUID").stringValue))
                EditorGUILayout.HelpBox("Ranged attack needs a projectile prefab", MessageType.Error);
        }

        private void DrawAttackArea()
        {
            SelectedLevel = Mathf.Clamp(SelectedLevel, 0, Levels.arraySize - 1);

            int range = Mathf.FloorToInt(GetLevelField(SelectedLevel, nameof(UnitLevel.AttackRange)).floatValue);
            int rows = GetLevelField(SelectedLevel, nameof(UnitLevel.AttackRows)).intValue;
            EditorGUILayout.LabelField(
                $"Level {SelectedLevel + 1}: {range} to the side, {rows} up and down  ·  Click a level number to switch",
                EditorStyles.miniLabel);

            int halfWidth = range + AreaMargin;
            int halfHeight = rows + AreaMargin;
            int columns = halfWidth * 2 + 1;
            int lines = halfHeight * 2 + 1;

            float available = EditorGUIUtility.currentViewWidth - 40f;
            float size = Mathf.Min(AreaCellSize, available / columns);
            var area = GUILayoutUtility.GetRect(0f, size * lines, GUILayout.ExpandWidth(true));
            if (Event.current.type != EventType.Repaint) return;

            float left = area.x + (area.width - size * columns) * 0.5f;
            for (int y = -halfHeight; y <= halfHeight; y++)
            {
                for (int x = -halfWidth; x <= halfWidth; x++)
                {
                    var cell = new Rect(left + (x + halfWidth) * size, area.y + (y + halfHeight) * size,
                        size - 1f, size - 1f);
                    bool isUnit = x == 0 && y == 0;
                    bool isAttacked = x != 0 && Mathf.Abs(x) <= range && Mathf.Abs(y) <= rows;
                    EditorGUI.DrawRect(cell, isUnit ? UnitColor : isAttacked ? AttackColor : AreaCellColor);
                }
            }
        }

        protected override string GetComputedValue(Column column, int index)
        {
            return column == PowerColumn
                ? FormatGrowth(index, GetPowerValue)
                : GetPower(index).Dps.ToString("0.#");
        }

        private float GetPowerValue(int index) => GetPower(index).Value;

        private UnitPower GetPower(int index) => new UnitPower(
            GetLevelField(index, nameof(UnitLevel.HP)).intValue,
            GetLevelField(index, nameof(UnitLevel.Damage)).intValue *
            GetLevelField(index, nameof(UnitLevel.AttackSpeed)).floatValue);

        protected override void SetDefaults(SerializedProperty level)
        {
            var defaults = new UnitLevel();
            level.FindPropertyRelative(nameof(UnitLevel.HP)).intValue = defaults.HP;
            level.FindPropertyRelative(nameof(UnitLevel.Damage)).intValue = defaults.Damage;
            level.FindPropertyRelative(nameof(UnitLevel.AttackSpeed)).floatValue = defaults.AttackSpeed;
            level.FindPropertyRelative(nameof(UnitLevel.AttackRange)).floatValue = defaults.AttackRange;
            level.FindPropertyRelative(nameof(UnitLevel.AttackRows)).intValue = defaults.AttackRows;
            level.FindPropertyRelative(nameof(UnitLevel.MoveSpeed)).floatValue = defaults.MoveSpeed;
        }

        protected override void DrawStage(Rect rect, SerializedProperty stage)
        {
            var from = new Rect(rect.x, rect.y, FromLevelWidth, rect.height);
            DrawFromLevel(from, stage);

            EditorGUIUtility.labelWidth = 32f;
            DrawPopup(Rect.MinMaxRect(from.xMax + 10f, rect.y, rect.xMax, rect.yMax),
                SkinField, stage.FindPropertyRelative(SkinField), _skins);
        }

        protected override void SetStageDefaults(SerializedProperty stage)
        {
            stage.FindPropertyRelative(SkinField).stringValue = _skins.FirstOrDefault() ?? "default";
        }

        private string[] GetSkins()
        {
            var prefab = Prefab;
            var skeleton = prefab == null ? null : prefab.GetComponentInChildren<SkeletonAnimation>(true);
            if (skeleton == null || skeleton.skeletonDataAsset == null) return Array.Empty<string>();

            var data = skeleton.skeletonDataAsset.GetSkeletonData(true);
            return data == null ? Array.Empty<string>() : data.Skins.Select(skin => skin.Name).ToArray();
        }
    }
}
