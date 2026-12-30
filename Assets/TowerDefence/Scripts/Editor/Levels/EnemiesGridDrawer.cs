using System.Collections.Generic;
using System.IO;
using System.Linq;
using TowerDefence.Scripts.Editor.Units;
using TowerDefence.Scripts.Game.Configs.Enemies;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Levels
{
    internal class EnemiesGridDrawer
    {
        private enum Tool { Select, Erase, Enemy, Squad }

        private const int CellSize = 46;
        private const int HeaderHeight = 18;
        private const int RowLabelWidth = 46;
        private const int LevelHeight = 13;
        private const int EmptyColumns = 5;
        private const int AddedColumns = 5;
        private const int BrushesPerRow = 4;
        private const string SquadsFolder = "Assets/TowerDefence/Configs/Enemies/Squad";

        private static readonly string[] BasicTools = { "Select", "Erase" };
        private static readonly Color EmptyColor = new Color(.22f, .22f, .25f);
        private static readonly Color OutsideColor = new Color(.35f, .15f, .15f);
        private static readonly Color InvalidColor = new Color(.9f, .1f, .1f);
        private static readonly Color LevelColor = new Color(0f, 0f, 0f, .6f);
        private static readonly Color PreviewColor = new Color(1f, 1f, 1f, .35f);
        private static readonly Color BlockedColor = new Color(1f, .1f, .1f, .5f);

        private readonly SerializedObject _target;
        private readonly EnemyCatalogConfig _catalog;

        private List<SquadConfig> _squads = new List<SquadConfig>();
        private Tool _tool;
        private string _enemyId = "";
        private int _enemyLevel = 1;
        private int _squadIndex;

        private Vector2 _scroll;
        private int _columns;
        private Vector2Int _selectionStart;
        private Vector2Int _selectionEnd;
        private bool _hasSelection;
        private bool _isErasing;
        private bool _isMoving;
        private Vector2Int _moveStart;
        private Vector2Int _moveOffset;

        public bool NeedsRepaint => _tool == Tool.Squad;

        public EnemiesGridDrawer(SerializedObject target)
        {
            _target = target;
            _catalog = FindAssets<EnemyCatalogConfig>().FirstOrDefault();
            RefreshSquads();
        }

        public UnitPower GetPower(SerializedProperty enemies)
        {
            var power = new UnitPower();
            for (int i = 0; i < enemies.arraySize; i++)
            {
                var item = enemies.GetArrayElementAtIndex(i);
                var enemy = FindEnemy(item.FindPropertyRelative(nameof(EnemySpawnSettings.EnemyId)).stringValue);
                int level = item.FindPropertyRelative(nameof(EnemySpawnSettings.Level)).intValue;
                if (enemy != null && level >= 1 && level <= enemy.MaxLevel)
                    power += UnitPower.Get(enemy.GetLevel(level));
            }

            return power;
        }

        public int Draw(SerializedProperty enemies, int rowsCount, float? columnInterval = null)
        {
            DrawPalette();

            int usedColumns = 1;
            int usedRows = 1;
            foreach (var position in GetOccupied(enemies).Keys)
            {
                usedColumns = Mathf.Max(usedColumns, position.x + 1);
                usedRows = Mathf.Max(usedRows, position.y + 1);
            }

            if (_columns == 0 && enemies.arraySize == 0)
                _columns = EmptyColumns;

            _columns = Mathf.Max(_columns, usedColumns);
            int columns = _columns;
            int rows = Mathf.Max(rowsCount, usedRows);

            _scroll = EditorGUILayout.BeginScrollView(_scroll,
                GUILayout.Height(HeaderHeight + rows * CellSize + 20));
            var rect = GUILayoutUtility.GetRect(RowLabelWidth + columns * CellSize,
                HeaderHeight + rows * CellSize, GUILayout.ExpandWidth(false));
            var area = new Rect(rect.x + RowLabelWidth, rect.y + HeaderHeight,
                columns * CellSize, rows * CellSize);

            HandleMouse(area, enemies, rowsCount);
            if (Event.current.type == EventType.Repaint)
                DrawGrid(area, GetOccupied(enemies), rowsCount, columnInterval);
            EditorGUILayout.EndScrollView();

            int newColumns = DrawColumnButtons(columns, usedColumns);
            if (newColumns != columns)
            {
                _columns = newColumns;
                _scroll.x = newColumns * CellSize;
            }

            int newRows = DrawRowButtons(rowsCount, usedRows);

            DrawErrors(enemies, rowsCount);
            if (_tool == Tool.Select)
                DrawSelection(enemies);

            return newRows;
        }

        private static int DrawRowButtons(int rows, int usedRows)
        {
            int result = rows;
            EditorGUILayout.BeginHorizontal();
            using (new EditorGUI.DisabledScope(rows <= usedRows))
            {
                if (GUILayout.Button("- Row", EditorStyles.miniButton))
                    result = rows - 1;
            }

            if (GUILayout.Button("+ Row", EditorStyles.miniButton))
                result = rows + 1;
            EditorGUILayout.EndHorizontal();
            return result;
        }

        private static int DrawColumnButtons(int columns, int usedColumns)
        {
            int result = columns;
            EditorGUILayout.BeginHorizontal();
            using (new EditorGUI.DisabledScope(columns <= usedColumns))
            {
                if (GUILayout.Button("- Column", EditorStyles.miniButton))
                    result = columns - 1;
                if (GUILayout.Button("Remove Empty", EditorStyles.miniButton))
                    result = usedColumns;
            }

            if (GUILayout.Button("+ Column", EditorStyles.miniButton))
                result = columns + 1;
            if (GUILayout.Button($"+ {AddedColumns} Columns", EditorStyles.miniButton))
                result = columns + AddedColumns;
            EditorGUILayout.EndHorizontal();
            return result;
        }

        private void DrawPalette()
        {
            EditorGUILayout.Space();
            int basic = GUILayout.Toolbar(_tool <= Tool.Erase ? (int)_tool : -1, BasicTools);
            if (basic >= 0 && basic != (int)_tool)
                SetTool((Tool)basic);

            DrawEnemyBrushes();
            DrawSquadBrushes();
        }

        private void DrawEnemyBrushes()
        {
            if (_catalog == null)
            {
                EditorGUILayout.HelpBox("EnemyCatalogConfig not found", MessageType.Warning);
                return;
            }

            var ids = _catalog.Items
                .Where(item => item != null && !string.IsNullOrWhiteSpace(item.ID))
                .Select(item => item.ID)
                .ToList();

            EditorGUILayout.LabelField("Enemies", EditorStyles.miniBoldLabel);
            if (ids.Count == 0)
            {
                EditorGUILayout.HelpBox("EnemyCatalogConfig is empty", MessageType.Info);
                return;
            }

            int current = _tool == Tool.Enemy ? ids.IndexOf(_enemyId) : -1;
            int index = GUILayout.SelectionGrid(current, ids.ToArray(), BrushesPerRow);
            if (index != current && index >= 0)
            {
                SetTool(Tool.Enemy);
                _enemyId = ids[index];
                _enemyLevel = 1;
            }

            if (_tool != Tool.Enemy) return;

            var enemy = FindEnemy(_enemyId);
            if (enemy == null || enemy.MaxLevel == 0)
            {
                EditorGUILayout.HelpBox($"\"{_enemyId}\" has no levels in EnemyConfig", MessageType.Warning);
                return;
            }

            _enemyLevel = DrawLevel(_enemyLevel, enemy.MaxLevel);
        }

        private void DrawSquadBrushes()
        {
            _squads.RemoveAll(item => item == null);
            if (_squads.Count == 0) return;

            EditorGUILayout.LabelField("Squads", EditorStyles.miniBoldLabel);
            var names = _squads.Select(GetSquadName).ToArray();
            int current = _tool == Tool.Squad ? _squadIndex : -1;
            int index = GUILayout.SelectionGrid(current, names, BrushesPerRow);
            if (index == current || index < 0) return;

            SetTool(Tool.Squad);
            _squadIndex = index;
        }

        private static string GetSquadName(SquadConfig squad)
        {
            string name = squad.name.Replace("Squad_", "");
            return string.IsNullOrWhiteSpace(name) ? squad.name : name;
        }

        private static int DrawLevel(int level, int maxLevel)
        {
            var levels = Enumerable.Range(1, maxLevel).ToArray();
            return EditorGUILayout.IntPopup("Level", level,
                levels.Select(item => item.ToString()).ToArray(), levels);
        }

        private void HandleMouse(Rect area, SerializedProperty enemies, int rowsCount)
        {
            var e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);
            var type = e.GetTypeForControl(id);

            if (type == EventType.ContextClick && area.Contains(e.mousePosition))
            {
                e.Use();
            }
            else if (type == EventType.MouseDown && e.button <= 1 && area.Contains(e.mousePosition))
            {
                GUIUtility.hotControl = id;
                GUIUtility.keyboardControl = 0;
                _isErasing = e.button == 1 || _tool == Tool.Erase;

                var point = GetPoint(area, e.mousePosition);
                if (_isErasing)
                {
                    Remove(enemies, point);
                }
                else if (_tool == Tool.Select)
                {
                    BeginSelection(enemies, point);
                }
                else if (_tool == Tool.Enemy)
                {
                    Paint(enemies, point, rowsCount);
                }
                else
                {
                    PlaceSquad(enemies, point, rowsCount);
                }

                e.Use();
            }
            else if (GUIUtility.hotControl == id && type == EventType.MouseDrag)
            {
                var point = GetPoint(area, e.mousePosition);
                if (_isErasing)
                    Remove(enemies, point);
                else if (_isMoving)
                    _moveOffset = GetMoveOffset(enemies, point - _moveStart, rowsCount);
                else if (_tool == Tool.Select)
                    _selectionEnd = point;
                else if (_tool == Tool.Enemy)
                    Paint(enemies, point, rowsCount);

                e.Use();
            }
            else if (GUIUtility.hotControl == id && type == EventType.MouseUp)
            {
                GUIUtility.hotControl = 0;
                if (_isMoving)
                    EndMove(enemies);

                e.Use();
            }
        }

        private void BeginSelection(SerializedProperty enemies, Vector2Int point)
        {
            _isMoving = IndexOf(enemies, point) >= 0;
            _moveStart = point;
            _moveOffset = Vector2Int.zero;

            if (_isMoving && IsSelected(point)) return;

            _selectionStart = _selectionEnd = point;
            _hasSelection = true;
        }

        private void EndMove(SerializedProperty enemies)
        {
            _isMoving = false;
            var occupied = GetOccupied(enemies);
            if (_moveOffset == Vector2Int.zero || !CanMove(occupied)) return;

            foreach (var item in occupied)
            {
                if (IsSelected(item.Key))
                    Position(item.Value).vector2IntValue = item.Key + _moveOffset;
            }

            _selectionStart += _moveOffset;
            _selectionEnd += _moveOffset;
        }

        private bool CanMove(Dictionary<Vector2Int, SerializedProperty> occupied)
        {
            return occupied.Keys
                .Where(IsSelected)
                .Select(position => position + _moveOffset)
                .All(position => IsSelected(position) || !occupied.ContainsKey(position));
        }

        private Vector2Int GetMoveOffset(SerializedProperty enemies, Vector2Int offset, int rowsCount)
        {
            var selected = GetOccupied(enemies).Keys.Where(IsSelected).ToList();
            if (selected.Count == 0) return Vector2Int.zero;

            int top = -selected.Min(position => position.y);
            int bottom = Mathf.Max(top, rowsCount - 1 - selected.Max(position => position.y));
            return new Vector2Int(
                Mathf.Max(offset.x, -selected.Min(position => position.x)),
                Mathf.Clamp(offset.y, top, bottom));
        }

        private static Vector2Int GetPoint(Rect area, Vector2 mouse)
        {
            var point = Vector2Int.FloorToInt((mouse - area.position) / CellSize);
            return new Vector2Int(
                Mathf.Clamp(point.x, 0, Mathf.RoundToInt(area.width / CellSize) - 1),
                Mathf.Clamp(point.y, 0, Mathf.RoundToInt(area.height / CellSize) - 1));
        }

        private void Paint(SerializedProperty enemies, Vector2Int point, int rowsCount)
        {
            if (point.y < rowsCount)
                Set(enemies, point, _enemyId, _enemyLevel);
        }

        private void PlaceSquad(SerializedProperty enemies, Vector2Int point, int rowsCount)
        {
            if (!TryGetSquad(out var squad) || !TryGetSquadOrigin(squad, point, rowsCount, out var origin))
                return;

            foreach (var enemy in squad.Enemies)
                Set(enemies, origin + enemy.Position, enemy.EnemyId, enemy.Level);
        }

        private bool TryGetSquad(out SquadConfig squad)
        {
            squad = _squadIndex >= 0 && _squadIndex < _squads.Count ? _squads[_squadIndex] : null;
            return squad != null && squad.Enemies != null && squad.Enemies.Length > 0;
        }

        private static bool TryGetSquadOrigin(SquadConfig squad, Vector2Int point, int rowsCount, out Vector2Int origin)
        {
            var min = GetMin(squad.Enemies);
            int height = squad.Enemies.Max(enemy => enemy.Position.y) - min.y + 1;
            origin = new Vector2Int(point.x, Mathf.Max(0, Mathf.Min(point.y, rowsCount - height))) - min;
            return height <= rowsCount;
        }

        private static Vector2Int GetMin(EnemySpawnSettings[] enemies)
        {
            return new Vector2Int(enemies.Min(enemy => enemy.Position.x), enemies.Min(enemy => enemy.Position.y));
        }

        private static void Set(SerializedProperty enemies, Vector2Int position, string id, int level)
        {
            int index = IndexOf(enemies, position);
            if (index < 0)
            {
                index = enemies.arraySize;
                enemies.arraySize++;
            }

            var enemy = enemies.GetArrayElementAtIndex(index);
            Position(enemy).vector2IntValue = position;
            Id(enemy).stringValue = id;
            Level(enemy).intValue = Mathf.Max(1, level);
        }

        private static void Remove(SerializedProperty enemies, Vector2Int position)
        {
            int index = IndexOf(enemies, position);
            if (index >= 0)
                enemies.DeleteArrayElementAtIndex(index);
        }

        private static int IndexOf(SerializedProperty enemies, Vector2Int position)
        {
            for (int i = 0; i < enemies.arraySize; i++)
            {
                if (Position(enemies.GetArrayElementAtIndex(i)).vector2IntValue == position)
                    return i;
            }

            return -1;
        }

        private static Dictionary<Vector2Int, SerializedProperty> GetOccupied(SerializedProperty enemies)
        {
            var occupied = new Dictionary<Vector2Int, SerializedProperty>();
            for (int i = 0; i < enemies.arraySize; i++)
            {
                var enemy = enemies.GetArrayElementAtIndex(i);
                occupied[Position(enemy).vector2IntValue] = enemy;
            }

            return occupied;
        }

        private void DrawSelection(SerializedProperty enemies)
        {
            var selected = GetOccupied(enemies)
                .Where(item => IsSelected(item.Key))
                .Select(item => item.Value)
                .ToList();

            if (selected.Count == 0)
            {
                EditorGUILayout.LabelField("Drag an enemy to move it  ·  Drag from an empty cell to select several", EditorStyles.miniLabel);
                return;
            }

            EditorGUILayout.LabelField($"Selected enemies: {selected.Count}", EditorStyles.boldLabel);

            string id = Id(selected[0]).stringValue;
            var config = FindEnemy(id);
            if (config != null && config.MaxLevel > 0 && selected.All(enemy => Id(enemy).stringValue == id))
            {
                int level = Level(selected[0]).intValue;
                EditorGUI.showMixedValue = selected.Any(enemy => Level(enemy).intValue != level);
                EditorGUI.BeginChangeCheck();
                level = DrawLevel(level, config.MaxLevel);
                if (EditorGUI.EndChangeCheck())
                {
                    foreach (var enemy in selected)
                        Level(enemy).intValue = level;
                }

                EditorGUI.showMixedValue = false;
            }

            EditorGUILayout.BeginHorizontal();
            bool isSaving = GUILayout.Button("Save as Squad");
            bool isDeleting = GUILayout.Button("Delete Selected");
            EditorGUILayout.EndHorizontal();

            if (isDeleting)
            {
                foreach (var position in selected.Select(enemy => Position(enemy).vector2IntValue).ToList())
                    Remove(enemies, position);
            }
            else if (isSaving)
            {
                var squad = selected.Select(enemy => new EnemySpawnSettings
                {
                    EnemyId = Id(enemy).stringValue,
                    Level = Level(enemy).intValue,
                    Position = Position(enemy).vector2IntValue
                }).ToArray();

                _target.ApplyModifiedProperties();
                SaveSquad(squad);
                GUIUtility.ExitGUI();
            }
        }

        private void SaveSquad(EnemySpawnSettings[] enemies)
        {
            if (!AssetDatabase.IsValidFolder(SquadsFolder))
                AssetDatabase.CreateFolder(Path.GetDirectoryName(SquadsFolder)?.Replace('\\', '/'), Path.GetFileName(SquadsFolder));

            string path = EditorUtility.SaveFilePanelInProject("Save Squad", "Squad_", "asset", "", SquadsFolder);
            if (string.IsNullOrEmpty(path)) return;

            var min = GetMin(enemies);
            foreach (var enemy in enemies)
                enemy.Position -= min;

            var squad = AssetDatabase.LoadAssetAtPath<SquadConfig>(path);
            if (squad == null)
            {
                squad = ScriptableObject.CreateInstance<SquadConfig>();
                squad.Enemies = enemies;
                AssetDatabase.CreateAsset(squad, AssetDatabase.GenerateUniqueAssetPath(path));
            }
            else
            {
                Undo.RecordObject(squad, "Save Squad");
                squad.Enemies = enemies;
                EditorUtility.SetDirty(squad);
            }

            AssetDatabase.SaveAssetIfDirty(squad);
            RefreshSquads();
        }

        private void DrawErrors(SerializedProperty enemies, int rowsCount)
        {
            int invalid = 0;
            int outside = 0;
            for (int i = 0; i < enemies.arraySize; i++)
            {
                var enemy = enemies.GetArrayElementAtIndex(i);
                if (!IsValid(Id(enemy).stringValue, Level(enemy).intValue)) invalid++;
                if (Position(enemy).vector2IntValue.y >= rowsCount) outside++;
            }

            if (invalid > 0)
                EditorGUILayout.HelpBox($"{invalid} enemies have unknown id or level", MessageType.Error);
            if (outside > 0)
                EditorGUILayout.HelpBox($"{outside} enemies are outside of the rows", MessageType.Error);
            if (_tool == Tool.Squad && TryGetSquad(out var squad)
                && !TryGetSquadOrigin(squad, Vector2Int.zero, rowsCount, out _))
                EditorGUILayout.HelpBox("Squad is higher than the grid", MessageType.Warning);
        }

        private void DrawGrid(Rect area, Dictionary<Vector2Int, SerializedProperty> occupied,
            int rowsCount, float? interval)
        {
            var labelStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 10,
                clipping = TextClipping.Clip,
                wordWrap = true,
                padding = new RectOffset()
            };
            style.normal.textColor = Color.white;

            int columns = Mathf.RoundToInt(area.width / CellSize);
            int rows = Mathf.RoundToInt(area.height / CellSize);

            for (int x = 0; x < columns; x++)
                GUI.Label(new Rect(area.x + x * CellSize, area.y - HeaderHeight, CellSize, HeaderHeight),
                    interval.HasValue ? $"{x * interval.Value:0.##}s" : (x + 1).ToString(), labelStyle);

            for (int y = 0; y < rows; y++)
            {
                GUI.Label(new Rect(area.x - RowLabelWidth, area.y + y * CellSize, RowLabelWidth, CellSize),
                    $"Row {y}", labelStyle);

                for (int x = 0; x < columns; x++)
                {
                    var position = new Vector2Int(x, y);
                    var rect = GetCellRect(area, position);
                    if (_tool == Tool.Select && IsSelected(position))
                        EditorGUI.DrawRect(new Rect(rect.x - 2, rect.y - 2, rect.width + 4, rect.height + 4),
                            Color.white);

                    EditorGUI.DrawRect(rect, y < rowsCount ? EmptyColor : OutsideColor);
                    if (occupied.TryGetValue(position, out var enemy))
                        DrawEnemy(rect, Id(enemy).stringValue, Level(enemy).intValue, style);
                }
            }

            DrawSquadPreview(area, rowsCount);
            DrawMovePreview(area, occupied);
        }

        private void DrawEnemy(Rect rect, string id, int level, GUIStyle style)
        {
            EditorGUI.DrawRect(rect, IsValid(id, level) ? GetColor(id) : InvalidColor);
            GUI.Label(new Rect(rect.x, rect.y, rect.width, rect.height - LevelHeight), id, style);

            var footer = new Rect(rect.x, rect.yMax - LevelHeight, rect.width, LevelHeight);
            EditorGUI.DrawRect(footer, LevelColor);
            GUI.Label(footer, $"Lv {level}", style);
        }

        private void DrawSquadPreview(Rect area, int rowsCount)
        {
            var mouse = Event.current.mousePosition;
            if (_tool != Tool.Squad || !area.Contains(mouse) || !TryGetSquad(out var squad)
                || !TryGetSquadOrigin(squad, GetPoint(area, mouse), rowsCount, out var origin))
                return;

            foreach (var enemy in squad.Enemies)
                EditorGUI.DrawRect(GetCellRect(area, origin + enemy.Position), PreviewColor);
        }

        private void DrawMovePreview(Rect area, Dictionary<Vector2Int, SerializedProperty> occupied)
        {
            if (!_isMoving || _moveOffset == Vector2Int.zero) return;

            var color = CanMove(occupied) ? PreviewColor : BlockedColor;
            foreach (var position in occupied.Keys.Where(IsSelected))
                EditorGUI.DrawRect(GetCellRect(area, position + _moveOffset), color);
        }

        private static Rect GetCellRect(Rect area, Vector2Int position)
        {
            return new Rect(area.x + position.x * CellSize + 2, area.y + position.y * CellSize + 2,
                CellSize - 4, CellSize - 4);
        }

        private bool IsSelected(Vector2Int position)
        {
            return _hasSelection
                   && position.x >= Mathf.Min(_selectionStart.x, _selectionEnd.x)
                   && position.x <= Mathf.Max(_selectionStart.x, _selectionEnd.x)
                   && position.y >= Mathf.Min(_selectionStart.y, _selectionEnd.y)
                   && position.y <= Mathf.Max(_selectionStart.y, _selectionEnd.y);
        }

        private Color GetColor(string id)
        {
            int index = 0;
            for (int i = 0; i < _catalog.Items.Count; i++)
            {
                if (_catalog.Items[i] != null && _catalog.Items[i].ID == id)
                    index = i;
            }

            return Color.HSVToRGB((0.55f + index * 0.618f) % 1f, 0.6f, 0.65f);
        }

        private EnemyConfig FindEnemy(string id) =>
            _catalog == null ? null : _catalog.Items.FirstOrDefault(item => item != null && item.ID == id);

        private bool IsValid(string id, int level)
        {
            var enemy = FindEnemy(id);
            return enemy != null && level >= 1 && level <= enemy.MaxLevel;
        }

        private void SetTool(Tool tool)
        {
            _tool = tool;
            _isMoving = false;
            _hasSelection = false;
        }

        public void ResetFocus()
        {
            _hasSelection = false;
            _scroll = Vector2.zero;
            _columns = 0;
            _isMoving = false;
            GUIUtility.keyboardControl = 0;
        }

        private void RefreshSquads()
        {
            _squads = FindAssets<SquadConfig>().OrderBy(item => item.name).ToList();
        }

        private static IEnumerable<T> FindAssets<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}")
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(item => item != null);
        }

        private static SerializedProperty Id(SerializedProperty enemy) =>
            enemy.FindPropertyRelative(nameof(EnemySpawnSettings.EnemyId));

        private static SerializedProperty Level(SerializedProperty enemy) =>
            enemy.FindPropertyRelative(nameof(EnemySpawnSettings.Level));

        private static SerializedProperty Position(SerializedProperty enemy) =>
            enemy.FindPropertyRelative(nameof(EnemySpawnSettings.Position));
    }
}
