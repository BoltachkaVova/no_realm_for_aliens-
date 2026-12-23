using TowerDefence.Scripts.Game.Configs;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Levels
{
    [CustomEditor(typeof(LevelConfig))]
    public class LevelConfigEditor : UnityEditor.Editor
    {
        private const int Step = 52;
        private const int LabelHeight = 18;
        private static readonly string[] Brushes = { "Empty", "Hero", "Altar", "Blocked" };
        private static readonly string[] Symbols = { "", "H", "A", "×" };
        private static readonly Color[] Colors =
        {
            new Color(.22f, .22f, .25f), new Color(.18f, .48f, .72f),
            new Color(.78f, .48f, .12f), new Color(.63f, .22f, .25f)
        };

        private int _brush = (int)CellType.Hero;
        private int _paint;
        private Vector2 _scroll;
        private Vector2Int _previous;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script", "gridSettings");
            var rows = serializedObject.FindProperty("gridSettings").FindPropertyRelative(nameof(GridSettings.Rows));
            int width = 0;
            for (int y = 0; y < rows.arraySize; y++)
                width = Mathf.Max(width, Cells(rows, y).arraySize);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Grid Settings", EditorStyles.boldLabel);
            int columns = EditorGUILayout.DelayedIntField("Columns", width);
            int height = EditorGUILayout.DelayedIntField("Rows", rows.arraySize);
            if (columns != width || height != rows.arraySize || width == 0)
            {
                width = Mathf.Clamp(columns, 1, 128);
                Resize(rows, width, Mathf.Clamp(height, 1, 128));
            }

            _brush = GUILayout.Toolbar(_brush, Brushes);
            EditorGUILayout.LabelField("Left drag to paint  ·  Right drag to erase", EditorStyles.miniLabel);
            _scroll = EditorGUILayout.BeginScrollView(_scroll,
                GUILayout.Height(Mathf.Min(360, rows.arraySize * Step + 20)));
            var area = GUILayoutUtility.GetRect(width * Step, rows.arraySize * Step, GUILayout.ExpandWidth(false));
            DrawGrid(rows, area);
            EditorGUILayout.EndScrollView();
            serializedObject.ApplyModifiedProperties();
        }

        private static SerializedProperty Cells(SerializedProperty rows, int y) =>
            rows.GetArrayElementAtIndex(y).FindPropertyRelative(nameof(RowSettings.Cells));

        private static void Resize(SerializedProperty rows, int width, int height)
        {
            int oldHeight = rows.arraySize;
            rows.arraySize = height;
            for (int y = 0; y < height; y++)
            {
                var cells = Cells(rows, y);
                int keep = y < oldHeight ? cells.arraySize : 0;
                cells.arraySize = width;
                // Unity may duplicate the last element when growing a serialized array.
                for (int x = keep; x < width; x++)
                    cells.GetArrayElementAtIndex(x).enumValueIndex = (int)CellType.Empty;
            }
        }

        private void DrawGrid(SerializedProperty rows, Rect area)
        {
            var e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);
            var type = e.GetTypeForControl(id);
            if (type == EventType.MouseDown && area.Contains(e.mousePosition) && e.button <= 1)
            {
                GUIUtility.hotControl = id;
                _paint = e.button == 1 ? (int)CellType.Empty : _brush;
                _previous = new Vector2Int(-1, -1);
            }

            if (GUIUtility.hotControl == id)
            {
                if (type == EventType.MouseUp)
                {
                    GUIUtility.hotControl = 0;
                    e.Use();
                }
                else if (type == EventType.MouseDown || type == EventType.MouseDrag)
                {
                    if (area.Contains(e.mousePosition))
                    {
                        var point = Vector2Int.FloorToInt((e.mousePosition - area.position) / Step);
                        if (_previous.x < 0) _previous = point;
                        var delta = point - _previous;
                        int steps = Mathf.Max(1, Mathf.Abs(delta.x), Mathf.Abs(delta.y));
                        for (int i = 1; i <= steps; i++)
                        {
                            var p = Vector2Int.RoundToInt(Vector2.Lerp(_previous, point, (float)i / steps));
                            var cells = Cells(rows, p.y);
                            if (p.x < cells.arraySize)
                                cells.GetArrayElementAtIndex(p.x).enumValueIndex = _paint;
                        }
                        _previous = point;
                        Repaint();
                    }
                    else _previous = new Vector2Int(-1, -1);
                    e.Use();
                }
            }

            if (type != EventType.Repaint) return;
            var style = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = Color.white;
            var coordinates = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(),
                fontSize = rows.arraySize > 100 || area.width > 100 * Step ? 9 : 11
            };
            for (int y = 0; y < rows.arraySize; y++)
            {
                var cells = Cells(rows, y);
                for (int x = 0; x < cells.arraySize; x++)
                {
                    int value = cells.GetArrayElementAtIndex(x).enumValueIndex;
                    var rect = new Rect(area.x + x * Step, area.y + y * Step, Step - 2, Step - LabelHeight);
                    EditorGUI.DrawRect(rect, Colors[value]);
                    GUI.Label(rect, Symbols[value], style);
                    var label = new Rect(rect.x, rect.yMax, rect.width, LabelHeight);
                    GUI.Label(label, new Vector2Int(x, y).ToString(), coordinates);
                }
            }
        }
    }
}
