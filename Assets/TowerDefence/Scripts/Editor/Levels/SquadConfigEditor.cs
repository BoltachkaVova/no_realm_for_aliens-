using System;
using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;

namespace TowerDefence.Scripts.Editor.Levels
{
    [CustomEditor(typeof(SquadConfig))]
    public class SquadConfigEditor : UnityEditor.Editor
    {
        private static readonly int RowsCount = new GridSettings().Rows.Length;

        private EnemiesGridDrawer _grid;
        private int _rows = RowsCount;

        public override bool RequiresConstantRepaint() => _grid != null && _grid.NeedsRepaint;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _grid ??= new EnemiesGridDrawer(serializedObject);

            var enemies = serializedObject.FindProperty(nameof(SquadConfig.Enemies));
            EditorGUILayout.LabelField($"Enemies: {enemies.arraySize}  \u00b7  {_grid.GetPower(enemies)}",
                EditorStyles.boldLabel);
            for (int i = 0; i < enemies.arraySize; i++)
            {
                var position = enemies.GetArrayElementAtIndex(i)
                    .FindPropertyRelative(nameof(EnemySpawnSettings.Position)).vector2IntValue;
                _rows = Math.Max(_rows, position.y + 1);
            }

            _rows = _grid.Draw(enemies, _rows);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
