using System;
using System.Linq;
using TowerDefence.Scripts.Editor.Units;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Levels
{
    internal class RoundsDrawer
    {
        private const int TabsPerRow = 4;
        private const float DefaultDelay = 10f;

        private readonly SerializedObject _target;
        private readonly EnemiesGridDrawer _grid;

        private int _round;
        private int _wave;

        public bool NeedsRepaint => _grid.NeedsRepaint;

        public RoundsDrawer(SerializedObject target)
        {
            _target = target;
            _grid = new EnemiesGridDrawer(target);
        }

        public void Draw(int rowsCount)
        {
            var rounds = _target.FindProperty("rounds");

            int roundsCount = rounds.arraySize;
            int round = DrawTabs(rounds, _round, "Round", null, out bool isRoundAdded);
            if (round != _round || roundsCount != rounds.arraySize)
            {
                _round = round;
                _wave = 0;
                _grid.ResetFocus();
            }

            if (isRoundAdded)
            {
                var added = rounds.GetArrayElementAtIndex(_round).FindPropertyRelative(nameof(RoundSettings.Waves));
                added.arraySize = 1;
                ResetWave(added.GetArrayElementAtIndex(0), 0);
            }

            if (rounds.arraySize == 0)
            {
                EditorGUILayout.HelpBox("Add a round", MessageType.Info);
                return;
            }

            var waves = rounds.GetArrayElementAtIndex(_round).FindPropertyRelative(nameof(RoundSettings.Waves));

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(GetSummary(waves), EditorStyles.miniLabel);

            int wavesCount = waves.arraySize;
            int wave = DrawTabs(waves, _wave, "Wave", GetWaveInfo, out bool isWaveAdded);
            if (wave != _wave || wavesCount != waves.arraySize)
            {
                _wave = wave;
                _grid.ResetFocus();
            }

            if (isWaveAdded)
                ResetWave(waves.GetArrayElementAtIndex(_wave), _wave);

            if (waves.arraySize == 0)
                EditorGUILayout.HelpBox("Add a wave", MessageType.Info);
            else
                DrawWave(waves.GetArrayElementAtIndex(_wave), rowsCount);

            EditorGUILayout.EndVertical();
        }

        private static int DrawTabs(SerializedProperty array, int index, string title,
            Func<SerializedProperty, string> getSuffix, out bool isAdded)
        {
            isAdded = false;
            index = Mathf.Clamp(index, 0, Mathf.Max(0, array.arraySize - 1));

            if (array.arraySize > 0)
            {
                var names = Enumerable.Range(0, array.arraySize)
                    .Select(item => $"{title} {item + 1}{getSuffix?.Invoke(array.GetArrayElementAtIndex(item))}")
                    .ToArray();
                index = GUILayout.SelectionGrid(index, names, Mathf.Min(TabsPerRow, names.Length));
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button($"Add {title}", EditorStyles.miniButton))
            {
                array.arraySize++;
                index = array.arraySize - 1;
                isAdded = true;
            }

            using (new EditorGUI.DisabledScope(array.arraySize == 0 || isAdded))
            {
                if (GUILayout.Button("Duplicate", EditorStyles.miniButton))
                {
                    array.GetArrayElementAtIndex(index).DuplicateCommand();
                    index++;
                }

                using (new EditorGUI.DisabledScope(index == 0))
                {
                    if (GUILayout.Button("◄", EditorStyles.miniButton, GUILayout.Width(28)))
                    {
                        array.MoveArrayElement(index, index - 1);
                        index--;
                    }
                }

                using (new EditorGUI.DisabledScope(index >= array.arraySize - 1))
                {
                    if (GUILayout.Button("►", EditorStyles.miniButton, GUILayout.Width(28)))
                    {
                        array.MoveArrayElement(index, index + 1);
                        index++;
                    }
                }

                if (GUILayout.Button("Delete", EditorStyles.miniButton))
                {
                    array.DeleteArrayElementAtIndex(index);
                    index = Mathf.Clamp(index, 0, Mathf.Max(0, array.arraySize - 1));
                    GUIUtility.keyboardControl = 0;
                }
            }

            EditorGUILayout.EndHorizontal();
            return index;
        }

        private void DrawWave(SerializedProperty wave, int rowsCount)
        {
            var waitForClear = wave.FindPropertyRelative(nameof(WaveSettings.WaitForClear));
            var interval = wave.FindPropertyRelative(nameof(WaveSettings.ColumnInterval));

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(waitForClear,
                new GUIContent("Wait For Clear", "Wait until all previous enemies are dead"));
            EditorGUILayout.PropertyField(wave.FindPropertyRelative(nameof(WaveSettings.Delay)),
                new GUIContent(GetDelayLabel(waitForClear.boolValue)));
            EditorGUILayout.PropertyField(interval, new GUIContent("Column Interval, sec"));

            var enemies = wave.FindPropertyRelative(nameof(WaveSettings.Enemies));
            EditorGUILayout.LabelField($"Enemies: {enemies.arraySize}  ·  {_grid.GetPower(enemies)}",
                EditorStyles.boldLabel);

            var rows = wave.FindPropertyRelative(nameof(WaveSettings.Rows));
            int current = rows.intValue > 0 ? rows.intValue : rowsCount;
            int result = _grid.Draw(enemies, current, interval.floatValue);
            if (result != current)
                rows.intValue = result;
        }

        private string GetDelayLabel(bool waitForClear)
        {
            if (waitForClear) return "Delay After Clear, sec";
            return _wave == 0 ? "Delay After Start, sec" : "Delay After Previous Start, sec";
        }

        private string GetWaveInfo(SerializedProperty wave)
        {
            var power = _grid.GetPower(wave.FindPropertyRelative(nameof(WaveSettings.Enemies)));
            return $"{GetPause(wave)}\nPower {power.Value:0}";
        }

        private static string GetPause(SerializedProperty wave)
        {
            float delay = wave.FindPropertyRelative(nameof(WaveSettings.Delay)).floatValue;
            bool isWaiting = wave.FindPropertyRelative(nameof(WaveSettings.WaitForClear)).boolValue;
            return isWaiting ? $" (clear +{delay:0.##}s)" : $" (+{delay:0.##}s)";
        }

        private string GetSummary(SerializedProperty waves)
        {
            int count = 0;
            var power = new UnitPower();
            for (int i = 0; i < waves.arraySize; i++)
            {
                var enemies = waves.GetArrayElementAtIndex(i).FindPropertyRelative(nameof(WaveSettings.Enemies));
                count += enemies.arraySize;
                power += _grid.GetPower(enemies);
            }

            return $"Waves: {waves.arraySize}  ·  Enemies: {count}  ·  {power}";
        }

        private static void ResetWave(SerializedProperty wave, int index)
        {
            wave.FindPropertyRelative(nameof(WaveSettings.WaitForClear)).boolValue = false;
            wave.FindPropertyRelative(nameof(WaveSettings.Delay)).floatValue = index == 0 ? 0f : DefaultDelay;
            wave.FindPropertyRelative(nameof(WaveSettings.ColumnInterval)).floatValue = 1f;
            wave.FindPropertyRelative(nameof(WaveSettings.Rows)).intValue = 0;
            wave.FindPropertyRelative(nameof(WaveSettings.Enemies)).ClearArray();
        }
    }
}
