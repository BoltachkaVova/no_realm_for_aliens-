using System.Linq;
using TowerDefence.Scripts.Editor.Previews;
using TowerDefence.Scripts.Editor.Progression;
using TowerDefence.Scripts.Editor.Units;
using TowerDefence.Scripts.Game.Configs.Heroes;
using TowerDefence.Scripts.Game.Configs.Statues;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Statues
{
    [CustomEditor(typeof(StatueConfig))]
    public class StatueConfigEditor : ProgressionConfigEditor
    {
        private const float PreviewSize = 64f;
        private const float DefaultEnergy = 25f;
        private const string EnergyKey = "TowerDefence.StatueConfig.TestEnergy";

        private static readonly Column HeroesColumn = new Column(null, "Heroes/min",
            "Heroes spawned per minute with the test energy");

        private static readonly Column PowerColumn = new Column(null, "Power/min",
            "Heroes per minute x hero power, and growth from the previous level", 1.6f);

        private static readonly Column[] StatueColumns =
        {
            new Column(nameof(StatueLevel.HP), "HP", "Health"),
            new Column(nameof(StatueLevel.EnergyToSpawn), "Energy", "Energy needed to spawn one hero"),
            HeroesColumn,
            PowerColumn
        };

        private static readonly Color PreviewColor = new Color(.5f, .5f, .5f, .18f);

        private SerializedProperty _id;
        private SerializedProperty _prefab;
        private SerializedProperty _heroId;
        private HeroConfig[] _heroes;
        private string[] _heroIds;
        private HeroConfig _hero;
        private float _energy;

        protected override Column[] Columns => StatueColumns;
        protected override float StageHeight => PreviewSize + 4f;

        protected override void OnEnable()
        {
            base.OnEnable();
            _id = serializedObject.FindProperty("id");
            _prefab = serializedObject.FindProperty("prefab");
            _heroId = serializedObject.FindProperty("heroId");

            _heroes = AssetDatabase.FindAssets($"t:{nameof(HeroCatalogConfig)}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<HeroCatalogConfig>)
                .Where(catalog => catalog != null)
                .SelectMany(catalog => catalog.Items)
                .Where(hero => hero != null && !string.IsNullOrEmpty(hero.ID))
                .ToArray();
            _energy = EditorPrefs.GetFloat(EnergyKey, DefaultEnergy);
            _heroIds = _heroes.Select(hero => hero.ID).Distinct().ToArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_id);
            EditorGUILayout.PropertyField(_prefab);
            DrawPopup(EditorGUILayout.GetControlRect(), "Hero", _heroId, _heroIds);
            _hero = _heroes.FirstOrDefault(item => item != null && item.ID == _heroId.stringValue);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Levels", EditorStyles.boldLabel);
            DrawTestEnergy();
            DrawLevels();
            if (_hero != null && _energy > 0f)
                DrawWeakLevels("Power/min", GetPowerPerMinute);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Stages", EditorStyles.boldLabel);
            DrawStages();
            DrawProblem();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawTestEnergy()
        {
            EditorGUI.BeginChangeCheck();
            _energy = Mathf.Max(0f, EditorGUILayout.FloatField(new GUIContent("Test Energy/sec",
                "Energy the statue cell gets from altars. Only for this table, not saved to the config"), _energy));
            if (EditorGUI.EndChangeCheck())
                EditorPrefs.SetFloat(EnergyKey, _energy);
        }

        protected override string GetComputedValue(Column column, int index)
        {
            if (column == HeroesColumn) return GetHeroesPerMinute(index).ToString("0.#");
            if (_hero == null || index >= _hero.MaxLevel) return "-";

            return FormatGrowth(index, GetPowerPerMinute);
        }

        private float GetHeroesPerMinute(int index)
        {
            float cost = GetLevelField(index, nameof(StatueLevel.EnergyToSpawn)).floatValue;
            return cost > 0f ? _energy * 60f / cost : 0f;
        }

        private float GetPowerPerMinute(int index)
        {
            if (_hero == null || index >= _hero.MaxLevel) return 0f;
            return GetHeroesPerMinute(index) * UnitPower.Get(_hero.GetLevel(index + 1)).Value;
        }

        protected override void SetDefaults(SerializedProperty level)
        {
            var defaults = new StatueLevel();
            level.FindPropertyRelative(nameof(StatueLevel.HP)).intValue = defaults.HP;
            level.FindPropertyRelative(nameof(StatueLevel.EnergyToSpawn)).floatValue = defaults.EnergyToSpawn;
        }

        protected override void DrawStage(Rect rect, SerializedProperty stage)
        {
            var view = stage.FindPropertyRelative(nameof(StatueStage.View));
            var preview = new Rect(rect.x, rect.y, PreviewSize, PreviewSize);
            EditorGUI.DrawRect(preview, PreviewColor);
            SpriteIcon.Draw(preview, view.objectReferenceValue as Sprite);

            float height = RowHeight - 4f;
            var line = Rect.MinMaxRect(preview.xMax + 8f, rect.y, rect.xMax, rect.y + height);
            DrawFromLevel(new Rect(line.x, line.y, FromLevelWidth, height), stage);

            EditorGUIUtility.labelWidth = 66f;
            line.y += RowHeight;
            EditorGUI.PropertyField(line, stage.FindPropertyRelative(nameof(StatueStage.TypeStatue)),
                new GUIContent("Label", "Level label: stone, silver or gold"));

            line.y += RowHeight;
            EditorGUI.ObjectField(line, view, typeof(Sprite), new GUIContent("View"));
        }

        protected override string GetProblem()
        {
            string problem = base.GetProblem();
            if (problem != null) return problem;

            for (int i = 0; i < Stages.arraySize; i++)
            {
                if (Stages.GetArrayElementAtIndex(i)
                        .FindPropertyRelative(nameof(StatueStage.View)).objectReferenceValue == null)
                    return $"Stage {i + 1} has no view";
            }

            if (_hero == null)
                return $"Hero \"{_heroId.stringValue}\" is not in the hero catalog";

            return _hero.MaxLevel < Levels.arraySize
                ? $"{_hero.name} has {_hero.MaxLevel} levels, the statue has {Levels.arraySize}: " +
                  "the hero cannot spawn from higher levels"
                : null;
        }
    }
}
