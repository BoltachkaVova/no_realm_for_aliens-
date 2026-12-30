using System;
using System.Linq;
using TowerDefence.Scripts.Game.Configs.Progression;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Progression
{
    public abstract class ProgressionConfigEditor : UnityEditor.Editor
    {
        protected const float RowHeight = 22f;
        private const float LevelWidth = 30f;
        private const float RemoveWidth = 24f;
        protected const float FromLevelWidth = 110f;

        private static readonly Color[] StageColors =
        {
            new Color(.45f, .5f, .56f), new Color(.25f, .58f, .85f),
            new Color(.9f, .66f, .15f), new Color(.65f, .4f, .85f)
        };

        private static readonly Color OddRowColor = new Color(.5f, .5f, .5f, .1f);
        private static readonly Color MissingColor = new Color(1f, .5f, .5f);

        protected SerializedProperty Levels { get; private set; }
        protected SerializedProperty Stages { get; private set; }
        protected int SelectedLevel { get; set; }

        protected abstract Column[] Columns { get; }
        protected virtual bool CanSelectLevel => false;
        protected virtual float StageHeight => RowHeight;

        protected virtual void OnEnable()
        {
            Levels = serializedObject.FindProperty("levels");
            Stages = serializedObject.FindProperty("stages");
        }

        protected abstract void SetDefaults(SerializedProperty level);
        protected abstract void DrawStage(Rect rect, SerializedProperty stage);
        protected virtual void SetStageDefaults(SerializedProperty stage) { }
        protected virtual string GetComputedValue(Column column, int index) => string.Empty;

        protected void DrawLevels()
        {
            EditorGUILayout.LabelField("Click a column title to fill all levels", EditorStyles.miniLabel);

            var header = EditorGUILayout.GetControlRect(false, RowHeight);
            for (int i = 0; i < Columns.Length; i++)
                DrawHeader(GetCell(header, i), Columns[i]);

            for (int level = 0; level < Levels.arraySize; level++)
            {
                var row = EditorGUILayout.GetControlRect(false, RowHeight);
                if (level % 2 == 1)
                    EditorGUI.DrawRect(row, OddRowColor);

                DrawLevelNumber(new Rect(row.x, row.y + 1f, LevelWidth - 4f, row.height - 2f), level + 1);

                var item = Levels.GetArrayElementAtIndex(level);
                for (int i = 0; i < Columns.Length; i++)
                    DrawValue(GetCell(row, i), item, level, Columns[i]);
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("+ Level", EditorStyles.miniButtonLeft))
                AddLevel();

            using (new EditorGUI.DisabledScope(Levels.arraySize <= 1))
            {
                if (GUILayout.Button("- Level", EditorStyles.miniButtonRight))
                    Levels.arraySize--;
            }
            EditorGUILayout.EndHorizontal();
        }

        protected void DrawWeakLevels(string title, Func<int, float> getPower)
        {
            var weak = Enumerable.Range(1, Mathf.Max(0, Levels.arraySize - 1))
                .Where(index => getPower(index) <= getPower(index - 1))
                .Select(index => index + 1)
                .ToArray();

            if (weak.Length > 0)
                EditorGUILayout.HelpBox($"{title} does not grow at levels: {string.Join(", ", weak)}",
                    MessageType.Warning);
        }

        protected static string FormatGrowth(int index, Func<int, float> getPower)
        {
            float value = getPower(index);
            float previous = index == 0 ? 0f : getPower(index - 1);
            if (previous <= 0f) return value.ToString("0");

            return $"{value:0} ({(value / previous - 1f) * 100f:+0;-0;0}%)";
        }

        private void DrawHeader(Rect rect, Column column)
        {
            var content = new GUIContent(column.Title, column.Tooltip);
            if (column.Field == null)
            {
                GUI.Label(rect, content, EditorStyles.centeredGreyMiniLabel);
                return;
            }

            if (!GUI.Button(rect, content, EditorStyles.miniButton)) return;

            var menu = new GenericMenu();
            if (Levels.arraySize > 1)
            {
                menu.AddItem(new GUIContent("Same as level 1"), false, () => Fill(column.Field, false));
                menu.AddItem(new GUIContent("Even growth from first to last level"), false,
                    () => Fill(column.Field, true));
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Add more levels to fill"));
            }

            menu.DropDown(rect);
        }

        private void DrawLevelNumber(Rect rect, int level)
        {
            int stage = GetStageIndex(level);
            if (stage >= 0)
                EditorGUI.DrawRect(rect, StageColors[stage % StageColors.Length]);

            if (!CanSelectLevel)
            {
                GUI.Label(rect, level.ToString(), GetLevelStyle());
                return;
            }

            if (level - 1 == SelectedLevel)
                EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - 3f, rect.width, 3f), Color.white);

            if (GUI.Button(rect, level.ToString(), GetLevelStyle()))
            {
                SelectedLevel = level - 1;
                GUIUtility.keyboardControl = 0;
            }
        }

        private void DrawValue(Rect rect, SerializedProperty level, int index, Column column)
        {
            rect.y += 2f;
            rect.height -= 4f;

            if (column.Field == null)
            {
                GUI.Label(rect, GetComputedValue(column, index), EditorStyles.centeredGreyMiniLabel);
                return;
            }

            EditorGUI.PropertyField(rect, level.FindPropertyRelative(column.Field), GUIContent.none);
        }

        private void AddLevel()
        {
            Levels.arraySize++;
            if (Levels.arraySize == 1)
                SetDefaults(Levels.GetArrayElementAtIndex(0));
        }

        private void Fill(string field, bool isGrowing)
        {
            serializedObject.Update();

            int last = Levels.arraySize - 1;
            float from = GetNumber(GetLevelField(0, field));
            float to = isGrowing ? GetNumber(GetLevelField(last, field)) : from;

            for (int i = 1; i <= last; i++)
                SetNumber(GetLevelField(i, field), Mathf.Lerp(from, to, i / (float)last));

            serializedObject.ApplyModifiedProperties();
        }

        protected SerializedProperty GetLevelField(int index, string field) =>
            Levels.GetArrayElementAtIndex(index).FindPropertyRelative(field);

        private static float GetNumber(SerializedProperty property) =>
            property.propertyType == SerializedPropertyType.Integer ? property.intValue : property.floatValue;

        private static void SetNumber(SerializedProperty property, float value)
        {
            if (property.propertyType == SerializedPropertyType.Integer)
                property.intValue = Mathf.RoundToInt(value);
            else
                property.floatValue = Mathf.Round(value * 100f) / 100f;
        }

        protected void DrawStages()
        {
            int removed = -1;

            for (int i = 0; i < Stages.arraySize; i++)
            {
                var row = EditorGUILayout.GetControlRect(false, StageHeight);
                EditorGUI.DrawRect(new Rect(row.x, row.y + 1f, 6f, row.height - 2f),
                    StageColors[i % StageColors.Length]);

                var rect = Rect.MinMaxRect(row.x + 12f, row.y + 2f,
                    row.xMax - RemoveWidth - 4f, row.yMax - 2f);
                float labelWidth = EditorGUIUtility.labelWidth;
                DrawStage(rect, Stages.GetArrayElementAtIndex(i));
                EditorGUIUtility.labelWidth = labelWidth;

                using (new EditorGUI.DisabledScope(Stages.arraySize <= 1))
                {
                    if (GUI.Button(new Rect(row.xMax - RemoveWidth, rect.y, RemoveWidth, RowHeight - 4f),
                            "×", EditorStyles.miniButton))
                        removed = i;
                }
            }

            if (removed >= 0)
                Stages.DeleteArrayElementAtIndex(removed);

            if (GUILayout.Button("+ Stage", EditorStyles.miniButton))
                AddStage();
        }

        protected static void DrawFromLevel(Rect rect, SerializedProperty stage)
        {
            EditorGUIUtility.labelWidth = 66f;
            EditorGUI.PropertyField(rect, stage.FindPropertyRelative(nameof(BaseStage.FromLevel)),
                new GUIContent("From level"));
        }

        protected static void DrawPopup(Rect rect, string label, SerializedProperty property, string[] values)
        {
            if (values.Length == 0)
            {
                EditorGUI.PropertyField(rect, property, new GUIContent(label));
                return;
            }

            int index = Array.IndexOf(values, property.stringValue);
            var names = index >= 0
                ? values
                : values.Append($"{(property.stringValue == "" ? "empty" : property.stringValue)} (not found)").ToArray();

            var color = GUI.backgroundColor;
            if (index < 0)
                GUI.backgroundColor = MissingColor;

            EditorGUI.BeginChangeCheck();
            int selected = EditorGUI.Popup(rect, label, index < 0 ? values.Length : index, names);
            if (EditorGUI.EndChangeCheck() && selected < values.Length)
                property.stringValue = values[selected];

            GUI.backgroundColor = color;
        }

        private void AddStage()
        {
            int index = Stages.arraySize++;
            var stage = Stages.GetArrayElementAtIndex(index);
            var fromLevel = stage.FindPropertyRelative(nameof(BaseStage.FromLevel));
            if (index > 0)
            {
                fromLevel.intValue++;
                return;
            }

            fromLevel.intValue = 1;
            SetStageDefaults(stage);
        }

        protected void DrawProblem()
        {
            string problem = GetProblem();
            if (problem != null)
                EditorGUILayout.HelpBox(problem, MessageType.Error);
        }

        protected virtual string GetProblem()
        {
            if (Levels.arraySize == 0) return "Add a level";
            if (Stages.arraySize == 0) return "Add a stage";
            if (GetFromLevel(0) != 1) return "The first stage must start at level 1";

            for (int i = 1; i < Stages.arraySize; i++)
            {
                if (GetFromLevel(i) <= GetFromLevel(i - 1))
                    return $"Stage {i + 1} must start later than stage {i}";
            }

            return GetFromLevel(Stages.arraySize - 1) > Levels.arraySize
                ? $"The last stage starts after the last level ({Levels.arraySize})"
                : null;
        }

        private int GetStageIndex(int level)
        {
            for (int i = Stages.arraySize - 1; i >= 0; i--)
            {
                if (level >= GetFromLevel(i)) return i;
            }

            return -1;
        }

        private int GetFromLevel(int index) =>
            Stages.GetArrayElementAtIndex(index).FindPropertyRelative(nameof(BaseStage.FromLevel)).intValue;

        private Rect GetCell(Rect row, int column)
        {
            float width = (row.width - LevelWidth) / Columns.Sum(item => item.Weight);
            float offset = Columns.Take(column).Sum(item => item.Weight) * width;
            return new Rect(row.x + LevelWidth + offset, row.y,
                Columns[column].Weight * width - 2f, row.height);
        }

        private static GUIStyle GetLevelStyle() =>
            new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };

        protected class Column
        {
            public readonly string Field;
            public readonly string Title;
            public readonly string Tooltip;
            public readonly float Weight;

            public Column(string field, string title, string tooltip, float weight = 1f)
            {
                Field = field;
                Title = title;
                Tooltip = tooltip;
                Weight = weight;
            }
        }
    }
}
