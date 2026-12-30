using System.Collections.Generic;
using System.Linq;
using TowerDefence.Scripts.Editor.Previews;
using TowerDefence.Scripts.Editor.Levels;
using TowerDefence.Scripts.Game.Configs.Catalogs;
using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Configs.Experience;
using TowerDefence.Scripts.Game.Configs.Statues;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Experience
{
    [CustomEditor(typeof(ExperienceConfig))]
    public class ExperienceConfigEditor : UnityEditor.Editor
    {
        private const float IconSize = 48f;
        private const float RowHeight = IconSize + 4f;
        private const float FieldWidth = 90f;
        private const float RemoveWidth = 24f;

        private static readonly Color IconColor = new Color(.5f, .5f, .5f, .18f);
        private static readonly Color MissingColor = new Color(1f, .5f, .5f);

        private readonly Dictionary<string, Texture2D> _enemyIcons = new Dictionary<string, Texture2D>();

        private SerializedProperty _rewards;
        private EnemyConfig[] _enemies;
        private StatueConfig[] _statues;

        private void OnEnable()
        {
            _rewards = serializedObject.FindProperty("rewards");
            _enemies = FindItems<EnemyCatalogConfig, EnemyConfig>();
            _statues = FindItems<StatueCatalogConfig, StatueConfig>();
        }

        private void OnDisable()
        {
            foreach (var icon in _enemyIcons.Values)
                DestroyImmediate(icon);

            _enemyIcons.Clear();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            AddMissing(ExperienceType.EnemyKill, _enemies);
            AddMissing(ExperienceType.StatueUpgrade, _statues);

            if (InspectorSection.Draw("Enemy Kill"))
                DrawRewards(ExperienceType.EnemyKill);
            if (InspectorSection.Draw("Statue Upgrade"))
                DrawRewards(ExperienceType.StatueUpgrade);

            serializedObject.ApplyModifiedProperties();
        }

        private void AddMissing(ExperienceType type, IEnumerable<EntityConfig> items)
        {
            foreach (var item in items)
            {
                if (Find(type, item.ID) >= 0) continue;

                int index = _rewards.arraySize++;
                var reward = _rewards.GetArrayElementAtIndex(index);
                GetType(reward).intValue = (int)type;
                GetId(reward).stringValue = item.ID;
                GetExperience(reward).intValue = 0;
            }
        }

        private void DrawRewards(ExperienceType type)
        {
            int removed = -1;
            var empty = new List<string>();

            for (int i = 0; i < _rewards.arraySize; i++)
            {
                var reward = _rewards.GetArrayElementAtIndex(i);
                if (GetType(reward).intValue != (int)type) continue;

                if (DrawReward(type, reward))
                    removed = i;
                if (GetExperience(reward).intValue == 0)
                    empty.Add(GetId(reward).stringValue);
            }

            if (empty.Count > 0)
                EditorGUILayout.HelpBox("No experience: " + string.Join(", ", empty), MessageType.Warning);
            if (removed >= 0)
                _rewards.DeleteArrayElementAtIndex(removed);
        }

        private bool DrawReward(ExperienceType type, SerializedProperty reward)
        {
            string id = GetId(reward).stringValue;
            var row = EditorGUILayout.GetControlRect(false, RowHeight);
            var icon = new Rect(row.x, row.y + 2f, IconSize, IconSize);
            EditorGUI.DrawRect(icon, IconColor);

            bool isKnown = type == ExperienceType.EnemyKill ? DrawEnemy(icon, id) : DrawStatue(icon, id);

            float line = EditorGUIUtility.singleLineHeight;
            float y = row.center.y - line * 0.5f;
            var remove = new Rect(row.xMax - RemoveWidth, y, RemoveWidth, line);
            var field = new Rect(row.xMax - RemoveWidth - 4f - FieldWidth, y, FieldWidth, line);
            var label = new Rect(icon.xMax + 8f, y, field.x - icon.xMax - 12f, line);

            var color = GUI.color;
            if (!isKnown) GUI.color = MissingColor;
            GUI.Label(label, isKnown ? id : $"{id} (not in catalog)", EditorStyles.boldLabel);
            GUI.color = color;

            var experience = GetExperience(reward);
            EditorGUI.BeginChangeCheck();
            int value = EditorGUI.IntField(field, experience.intValue);
            if (EditorGUI.EndChangeCheck())
                experience.intValue = Mathf.Max(0, value);

            return !isKnown && GUI.Button(remove, "×", EditorStyles.miniButton);
        }

        private bool DrawEnemy(Rect rect, string id)
        {
            var enemy = _enemies.FirstOrDefault(item => item.ID == id);
            if (enemy == null) return false;

            if (!_enemyIcons.TryGetValue(id, out var icon))
            {
                string skin = enemy.StageCount > 0 && enemy.MaxLevel > 0 ? enemy.GetStage(1).Skin : string.Empty;
                icon = SpineIcon.Create(enemy.Prefab?.editorAsset, skin);
                _enemyIcons.Add(id, icon);
            }

            if (icon != null)
                GUI.DrawTexture(rect, icon, ScaleMode.ScaleToFit);

            return true;
        }

        private bool DrawStatue(Rect rect, string id)
        {
            var statue = _statues.FirstOrDefault(item => item.ID == id);
            if (statue == null) return false;

            if (statue.StageCount > 0 && statue.MaxLevel > 0)
                SpriteIcon.Draw(rect, statue.GetStage(1).View);

            return true;
        }

        private int Find(ExperienceType type, string id)
        {
            for (int i = 0; i < _rewards.arraySize; i++)
            {
                var reward = _rewards.GetArrayElementAtIndex(i);
                if (GetType(reward).intValue == (int)type && GetId(reward).stringValue == id)
                    return i;
            }

            return -1;
        }

        private static TItem[] FindItems<TCatalog, TItem>()
            where TCatalog : Catalog<TItem> where TItem : EntityConfig
        {
            return AssetDatabase.FindAssets($"t:{typeof(TCatalog).Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<TCatalog>)
                .Where(catalog => catalog != null)
                .SelectMany(catalog => catalog.Items)
                .Where(item => item != null && !string.IsNullOrWhiteSpace(item.ID))
                .ToArray();
        }

        private static SerializedProperty GetType(SerializedProperty reward) =>
            reward.FindPropertyRelative(nameof(ExperienceReward.Type));

        private static SerializedProperty GetId(SerializedProperty reward) =>
            reward.FindPropertyRelative(nameof(ExperienceReward.Id));

        private static SerializedProperty GetExperience(SerializedProperty reward) =>
            reward.FindPropertyRelative(nameof(ExperienceReward.Experience));
    }
}
