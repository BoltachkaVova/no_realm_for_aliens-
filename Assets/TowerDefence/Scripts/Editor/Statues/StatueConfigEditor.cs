using System.Linq;
using TowerDefence.Scripts.Editor.Progression;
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

        private static readonly Column[] StatueColumns =
        {
            new Column(nameof(StatueLevel.HP), "HP", "Health"),
            new Column(nameof(StatueLevel.EnergyToSpawn), "Energy", "Energy needed to spawn one hero")
        };

        private static readonly Color PreviewColor = new Color(.5f, .5f, .5f, .18f);

        private SerializedProperty _id;
        private SerializedProperty _prefab;
        private SerializedProperty _heroId;
        private HeroConfig[] _heroes;
        private string[] _heroIds;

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
            _heroIds = _heroes.Select(hero => hero.ID).Distinct().ToArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_id);
            EditorGUILayout.PropertyField(_prefab);
            DrawPopup(EditorGUILayout.GetControlRect(), "Hero", _heroId, _heroIds);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Levels", EditorStyles.boldLabel);
            DrawLevels();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Stages", EditorStyles.boldLabel);
            DrawStages();
            DrawProblem();

            serializedObject.ApplyModifiedProperties();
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
            DrawPreview(preview, view.objectReferenceValue as Sprite);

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

            var hero = _heroes.FirstOrDefault(item => item.ID == _heroId.stringValue);
            if (hero == null)
                return $"Hero \"{_heroId.stringValue}\" is not in the hero catalog";

            return hero.MaxLevel < Levels.arraySize
                ? $"{hero.name} has {hero.MaxLevel} levels, the statue has {Levels.arraySize}: " +
                  "the hero cannot spawn from higher levels"
                : null;
        }

        private static void DrawPreview(Rect rect, Sprite sprite)
        {
            EditorGUI.DrawRect(rect, PreviewColor);
            if (sprite == null) return;

            var texture = sprite.texture;
            var source = sprite.rect;
            float scale = Mathf.Min(rect.width / source.width, rect.height / source.height);
            var size = new Vector2(source.width, source.height) * scale;
            var area = new Rect(rect.center - size * 0.5f, size);
            GUI.DrawTextureWithTexCoords(area, texture, new Rect(
                source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height));
        }
    }
}
