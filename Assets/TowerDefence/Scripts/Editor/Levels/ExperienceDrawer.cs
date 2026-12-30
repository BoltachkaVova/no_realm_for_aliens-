using System.Collections.Generic;
using System.Linq;
using TowerDefence.Scripts.Game.Configs.Experience;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Levels
{
    internal class ExperienceDrawer
    {
        private const float BarHeight = 26f;
        private const float MarkerHeight = 16f;
        private const float MarkerWidth = 24f;
        private const float FieldWidth = 70f;
        private const float TitleWidth = 70f;

        private static readonly Color[] RoundColors =
        {
            new Color(.18f, .48f, .72f), new Color(.5f, .36f, .2f),
            new Color(.3f, .5f, .3f), new Color(.45f, .3f, .55f)
        };

        private readonly SerializedProperty _rounds;
        private readonly SerializedProperty _levels;
        private readonly SerializedObject _config;

        public ExperienceDrawer(SerializedObject target)
        {
            _rounds = target.FindProperty("rounds");
            _levels = target.FindProperty("experienceLevels");

            var config = AssetDatabase.FindAssets($"t:{nameof(ExperienceConfig)}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<ExperienceConfig>)
                .FirstOrDefault(item => item != null);
            if (config != null)
                _config = new SerializedObject(config);
        }

        public void Draw()
        {
            if (_config == null || _config.targetObject == null)
            {
                EditorGUILayout.HelpBox("ExperienceConfig not found", MessageType.Warning);
                return;
            }

            var missing = new SortedSet<string>();
            var rounds = GetRounds(missing);
            int total = rounds.Sum();

            EditorGUILayout.LabelField($"Enemies give: {total}  ·  Boosters: {CountReached(total)} of {_levels.arraySize}",
                EditorStyles.boldLabel);
            if (total > 0)
                DrawBar(rounds, total);

            DrawLevels(rounds, total);
            DrawButtons(total);

            if (missing.Count > 0)
                EditorGUILayout.HelpBox("No experience in ExperienceConfig: " + string.Join(", ", missing),
                    MessageType.Warning);
        }

        private int[] GetRounds(ISet<string> missing)
        {
            var rewards = GetRewards();
            var result = new int[_rounds.arraySize];

            for (int i = 0; i < result.Length; i++)
            {
                var waves = _rounds.GetArrayElementAtIndex(i).FindPropertyRelative(nameof(RoundSettings.Waves));
                for (int j = 0; j < waves.arraySize; j++)
                {
                    var enemies = waves.GetArrayElementAtIndex(j).FindPropertyRelative(nameof(WaveSettings.Enemies));
                    for (int k = 0; k < enemies.arraySize; k++)
                    {
                        string id = enemies.GetArrayElementAtIndex(k)
                            .FindPropertyRelative(nameof(EnemySpawnSettings.EnemyId)).stringValue;
                        if (rewards.TryGetValue(id, out int reward) && reward > 0)
                            result[i] += reward;
                        else
                            missing.Add(id);
                    }
                }
            }

            return result;
        }

        private Dictionary<string, int> GetRewards()
        {
            _config.Update();
            var rewards = _config.FindProperty("rewards");
            var result = new Dictionary<string, int>();

            for (int i = 0; i < rewards.arraySize; i++)
            {
                var reward = rewards.GetArrayElementAtIndex(i);
                if (reward.FindPropertyRelative(nameof(ExperienceReward.Type)).intValue != (int)ExperienceType.EnemyKill)
                    continue;

                result.TryAdd(reward.FindPropertyRelative(nameof(ExperienceReward.Id)).stringValue,
                    reward.FindPropertyRelative(nameof(ExperienceReward.Experience)).intValue);
            }

            return result;
        }

        private void DrawBar(int[] rounds, int total)
        {
            var area = EditorGUILayout.GetControlRect(false, BarHeight + MarkerHeight);
            if (Event.current.type != EventType.Repaint) return;

            var style = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                clipping = TextClipping.Clip
            };
            style.normal.textColor = Color.white;

            float x = area.x;
            for (int i = 0; i < rounds.Length; i++)
            {
                float width = area.width * rounds[i] / total;
                var rect = new Rect(x, area.y, width - 1f, BarHeight);
                EditorGUI.DrawRect(rect, RoundColors[i % RoundColors.Length]);
                GUI.Label(rect, $"Round {i + 1}: {rounds[i]}", style);
                x += width;
            }

            var markerStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter };
            int required = 0;
            for (int i = 0; i < _levels.arraySize; i++)
            {
                required += _levels.GetArrayElementAtIndex(i).intValue;
                if (required > total) break;

                float marker = area.x + area.width * required / total;
                EditorGUI.DrawRect(new Rect(marker - 2f, area.y, 2f, BarHeight + 2f), Color.white);
                float label = Mathf.Clamp(marker - MarkerWidth * 0.5f, area.x, area.xMax - MarkerWidth);
                GUI.Label(new Rect(label, area.y + BarHeight, MarkerWidth, MarkerHeight),
                    (i + 1).ToString(), markerStyle);
            }
        }

        private void DrawLevels(int[] rounds, int total)
        {
            int required = 0;
            for (int i = 0; i < _levels.arraySize; i++)
            {
                var level = _levels.GetArrayElementAtIndex(i);
                var row = EditorGUILayout.GetControlRect();
                GUI.Label(new Rect(row.x, row.y, TitleWidth, row.height), $"Booster {i + 1}");

                var field = new Rect(row.x + TitleWidth, row.y, FieldWidth, row.height);
                EditorGUI.BeginChangeCheck();
                int value = EditorGUI.IntField(field, level.intValue);
                if (EditorGUI.EndChangeCheck())
                    level.intValue = Mathf.Max(1, value);

                required += level.intValue;
                GUI.Label(Rect.MinMaxRect(field.xMax + 8f, row.y, row.xMax, row.yMax),
                    GetInfo(rounds, total, required), EditorStyles.miniLabel);
            }
        }

        private static string GetInfo(int[] rounds, int total, int required)
        {
            if (required > total)
                return $"At {required}: not enough enemies, {required - total} missing";

            int sum = 0;
            for (int i = 0; i < rounds.Length; i++)
            {
                if (sum + rounds[i] >= required)
                    return $"At {required}: round {i + 1}, {(required - sum) * 100 / rounds[i]}% of its experience";

                sum += rounds[i];
            }

            return string.Empty;
        }

        private void DrawButtons(int total)
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("+ Booster", EditorStyles.miniButton))
                _levels.arraySize++;

            using (new EditorGUI.DisabledScope(_levels.arraySize == 0))
            {
                if (GUILayout.Button("- Booster", EditorStyles.miniButton))
                    _levels.arraySize--;

                using (new EditorGUI.DisabledScope(total == 0))
                {
                    if (GUILayout.Button(new GUIContent("Spread Evenly",
                            "Equal steps, the last booster comes one step before the end"), EditorStyles.miniButton))
                        Spread(total);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void Spread(int total)
        {
            int step = Mathf.Max(1, total / (_levels.arraySize + 1));
            for (int i = 0; i < _levels.arraySize; i++)
                _levels.GetArrayElementAtIndex(i).intValue = step;

            GUIUtility.keyboardControl = 0;
        }

        private int CountReached(int total)
        {
            int required = 0;
            for (int i = 0; i < _levels.arraySize; i++)
            {
                required += _levels.GetArrayElementAtIndex(i).intValue;
                if (required > total) return i;
            }

            return _levels.arraySize;
        }
    }
}
