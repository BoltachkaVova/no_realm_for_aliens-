using System.Collections.Generic;
using System.Linq;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Altar;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Levels
{
    [CustomEditor(typeof(LevelConfig))]
    public class LevelConfigEditor : UnityEditor.Editor
    {
        private const int Step = 68;
        private const int LabelHeight = 16;
        private const int LevelHeight = 14;
        private const int DefaultBreakPrice = 100;

        private static readonly string[] Types = { "Empty", "Hero", "Altar", "Blocked" };
        private static readonly string[] Symbols = { "", "H", "A", "×" };
        private static readonly Color[] Colors =
        {
            new Color(.22f, .22f, .25f), new Color(.18f, .48f, .72f),
            new Color(.5f, .36f, .2f), new Color(.63f, .22f, .25f)
        };

        private static readonly Color AltarColor = new Color(.85f, .55f, .1f);
        private static readonly Color InvalidColor = new Color(.9f, .1f, .1f);
        private static readonly Color LevelColor = new Color(0f, 0f, 0f, .6f);

        private AltarCatalogConfig _altarCatalog;
        private RoundsDrawer _rounds;
        private BattleFieldDrawer _battleField;
        private ExperienceDrawer _experience;
        private Vector2 _scroll;
        private Vector2Int _selectionStart;
        private Vector2Int _selectionEnd;
        private bool _hasSelection;

        private void OnEnable()
        {
            var guid = AssetDatabase.FindAssets($"t:{nameof(AltarCatalogConfig)}").FirstOrDefault();
            if (guid != null)
                _altarCatalog = AssetDatabase.LoadAssetAtPath<AltarCatalogConfig>(AssetDatabase.GUIDToAssetPath(guid));
        }

        public override bool RequiresConstantRepaint() => _rounds != null && _rounds.NeedsRepaint;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script", "gridSettings", "battleField", "rounds",
                "experienceLevels");
            var rows = serializedObject.FindProperty("gridSettings").FindPropertyRelative(nameof(GridSettings.Rows));

            if (InspectorSection.Draw("Grid Settings"))
                DrawGridSettings(rows);

            if (InspectorSection.Draw("Battle Field"))
            {
                _battleField ??= new BattleFieldDrawer(serializedObject);
                _battleField.Draw();
            }

            if (InspectorSection.Draw("Rounds"))
            {
                _rounds ??= new RoundsDrawer(serializedObject);
                _rounds.Draw(rows.arraySize);
            }

            if (InspectorSection.Draw("Experience"))
            {
                _experience ??= new ExperienceDrawer(serializedObject);
                _experience.Draw();
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawGridSettings(SerializedProperty rows)
        {
            int width = 0;
            for (int y = 0; y < rows.arraySize; y++)
                width = Mathf.Max(width, Cells(rows, y).arraySize);

            int columns = EditorGUILayout.DelayedIntField("Columns", width);
            int height = EditorGUILayout.DelayedIntField("Rows", rows.arraySize);
            if (columns != width || height != rows.arraySize || width == 0)
            {
                width = Mathf.Clamp(columns, 1, 128);
                Resize(rows, width, Mathf.Clamp(height, 1, 128));
                _hasSelection = false;
            }

            EditorGUILayout.LabelField("Click a cell to edit  ·  Drag to select several", EditorStyles.miniLabel);
            _scroll = EditorGUILayout.BeginScrollView(_scroll,
                GUILayout.Height(Mathf.Min(420, rows.arraySize * Step + 20)));
            var area = GUILayoutUtility.GetRect(width * Step, rows.arraySize * Step, GUILayout.ExpandWidth(false));
            HandleSelection(area);
            if (Event.current.type == EventType.Repaint)
                DrawGrid(rows, area);
            EditorGUILayout.EndScrollView();

            DrawSelectedCells(rows);
        }

        private void HandleSelection(Rect area)
        {
            var e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);
            var type = e.GetTypeForControl(id);

            if (type == EventType.MouseDown && e.button == 0 && area.Contains(e.mousePosition))
            {
                GUIUtility.hotControl = id;
                GUIUtility.keyboardControl = 0;
                _selectionStart = _selectionEnd = GetPoint(area, e.mousePosition);
                _hasSelection = true;
                e.Use();
            }
            else if (GUIUtility.hotControl == id && type == EventType.MouseDrag)
            {
                _selectionEnd = GetPoint(area, e.mousePosition);
                e.Use();
            }
            else if (GUIUtility.hotControl == id && type == EventType.MouseUp)
            {
                GUIUtility.hotControl = 0;
                e.Use();
            }
        }

        private static Vector2Int GetPoint(Rect area, Vector2 mouse)
        {
            var point = Vector2Int.FloorToInt((mouse - area.position) / Step);
            return new Vector2Int(
                Mathf.Clamp(point.x, 0, Mathf.RoundToInt(area.width / Step) - 1),
                Mathf.Clamp(point.y, 0, Mathf.RoundToInt(area.height / Step) - 1));
        }

        private bool IsSelected(int x, int y)
        {
            return _hasSelection
                   && x >= Mathf.Min(_selectionStart.x, _selectionEnd.x)
                   && x <= Mathf.Max(_selectionStart.x, _selectionEnd.x)
                   && y >= Mathf.Min(_selectionStart.y, _selectionEnd.y)
                   && y <= Mathf.Max(_selectionStart.y, _selectionEnd.y);
        }

        private List<SerializedProperty> GetSelectedCells(SerializedProperty rows)
        {
            var selected = new List<SerializedProperty>();
            for (int y = 0; y < rows.arraySize; y++)
            {
                var cells = Cells(rows, y);
                for (int x = 0; x < cells.arraySize; x++)
                {
                    if (IsSelected(x, y))
                        selected.Add(cells.GetArrayElementAtIndex(x));
                }
            }

            return selected;
        }

        private void DrawSelectedCells(SerializedProperty rows)
        {
            var cells = GetSelectedCells(rows);
            if (cells.Count == 0)
            {
                EditorGUILayout.HelpBox("Select a cell", MessageType.Info);
                return;
            }

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(
                cells.Count == 1 ? $"Cell {_selectionStart}" : $"Selected cells: {cells.Count}",
                EditorStyles.boldLabel);

            int type = GetCellType(cells[0]);
            bool isMixed = cells.Any(cell => GetCellType(cell) != type);

            EditorGUI.BeginChangeCheck();
            int newType = GUILayout.Toolbar(isMixed ? -1 : type, Types);
            if (EditorGUI.EndChangeCheck() && newType >= 0)
            {
                foreach (var cell in cells.Where(cell => GetCellType(cell) != newType))
                    SetType(cell, newType);

                type = newType;
                isMixed = false;
            }

            if (isMixed)
                EditorGUILayout.LabelField("Different types", EditorStyles.miniLabel);
            else if (type == (int)CellType.Blocked)
                DrawBreakPrice(cells);
            else if (type == (int)CellType.Altar)
                DrawAltar(cells);

            EditorGUILayout.EndVertical();
        }

        private static void DrawBreakPrice(List<SerializedProperty> cells)
        {
            int price = Price(cells[0]).intValue;
            EditorGUI.showMixedValue = cells.Any(cell => Price(cell).intValue != price);
            EditorGUI.BeginChangeCheck();
            price = EditorGUILayout.IntField("Break Price", price);
            if (EditorGUI.EndChangeCheck())
            {
                foreach (var cell in cells)
                    Price(cell).intValue = Mathf.Max(0, price);
            }

            EditorGUI.showMixedValue = false;
        }

        private void DrawAltar(List<SerializedProperty> cells)
        {
            if (_altarCatalog == null)
            {
                EditorGUILayout.HelpBox("AltarCatalogConfig not found", MessageType.Warning);
                return;
            }

            var ids = new List<string> { "" };
            ids.AddRange(_altarCatalog.Items
                .Where(item => item != null && !string.IsNullOrWhiteSpace(item.ID))
                .Select(item => item.ID));
            var labels = ids.ToArray();
            labels[0] = "None (free place)";

            string id = AltarId(cells[0]).stringValue;
            bool isMixed = cells.Any(cell => AltarId(cell).stringValue != id);

            EditorGUI.showMixedValue = isMixed;
            EditorGUI.BeginChangeCheck();
            int index = EditorGUILayout.Popup("Altar", ids.IndexOf(id), labels);
            if (EditorGUI.EndChangeCheck() && index >= 0)
            {
                id = ids[index];
                isMixed = false;
                foreach (var cell in cells)
                {
                    AltarId(cell).stringValue = id;
                    AltarLevel(cell).intValue = 1;
                }
            }

            EditorGUI.showMixedValue = false;
            if (isMixed || string.IsNullOrEmpty(id)) return;

            var altar = FindAltar(id);
            if (altar == null)
            {
                EditorGUILayout.HelpBox($"\"{id}\" is not in AltarCatalogConfig", MessageType.Error);
                return;
            }

            if (altar.MaxLevel == 0)
            {
                EditorGUILayout.HelpBox($"\"{id}\" has no levels in AltarConfig", MessageType.Warning);
                return;
            }

            DrawAltarLevel(cells, altar);
        }

        private static void DrawAltarLevel(List<SerializedProperty> cells, AltarConfig altar)
        {
            var levels = Enumerable.Range(1, altar.MaxLevel).ToArray();
            int level = AltarLevel(cells[0]).intValue;

            EditorGUI.showMixedValue = cells.Any(cell => AltarLevel(cell).intValue != level);
            EditorGUI.BeginChangeCheck();
            level = EditorGUILayout.IntPopup("Level", level,
                levels.Select(item => item.ToString()).ToArray(), levels);
            if (EditorGUI.EndChangeCheck())
            {
                foreach (var cell in cells)
                    AltarLevel(cell).intValue = level;
            }

            EditorGUI.showMixedValue = false;

            if (level < 1 || level > altar.MaxLevel)
                EditorGUILayout.HelpBox($"\"{altar.ID}\" has no level {level}", MessageType.Error);
            else if (GetAltarSprite(altar, level) == null)
                EditorGUILayout.HelpBox($"Level {level} of \"{altar.ID}\" has no prefab with a sprite", MessageType.Warning);
        }

        private AltarConfig FindAltar(string id) =>
            _altarCatalog == null ? null : _altarCatalog.Items.FirstOrDefault(item => item != null && item.ID == id);

        internal static Sprite GetAltarSprite(AltarConfig altar, int level)
        {
            var prefab = altar.GetLevel(level).Prefab.editorAsset;
            if (prefab == null) return null;

            return prefab.GetComponentsInChildren<SpriteRenderer>(true)
                .Select(item => item.sprite)
                .FirstOrDefault(sprite => sprite != null);
        }

        private static SerializedProperty Cells(SerializedProperty rows, int y) =>
            rows.GetArrayElementAtIndex(y).FindPropertyRelative(nameof(RowSettings.Cells));

        private static SerializedProperty Price(SerializedProperty cell) =>
            cell.FindPropertyRelative(nameof(CellSettings.BreakPrice));

        private static SerializedProperty AltarId(SerializedProperty cell) =>
            cell.FindPropertyRelative(nameof(CellSettings.AltarId));

        private static SerializedProperty AltarLevel(SerializedProperty cell) =>
            cell.FindPropertyRelative(nameof(CellSettings.AltarLevel));

        private static int GetCellType(SerializedProperty cell) =>
            cell.FindPropertyRelative(nameof(CellSettings.Type)).enumValueIndex;

        private static void SetType(SerializedProperty cell, int type)
        {
            cell.FindPropertyRelative(nameof(CellSettings.Type)).enumValueIndex = type;
            Price(cell).intValue = type == (int)CellType.Blocked ? DefaultBreakPrice : 0;
            AltarId(cell).stringValue = "";
            AltarLevel(cell).intValue = 1;
        }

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
                    SetType(cells.GetArrayElementAtIndex(x), (int)CellType.Empty);
            }
        }

        private void DrawGrid(SerializedProperty rows, Rect area)
        {
            var style = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = Color.white;
            var smallStyle = new GUIStyle(style)
            {
                fontSize = 10,
                clipping = TextClipping.Clip,
                padding = new RectOffset()
            };
            var coordinates = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset()
            };

            for (int y = 0; y < rows.arraySize; y++)
            {
                var cells = Cells(rows, y);
                for (int x = 0; x < cells.arraySize; x++)
                {
                    var cell = cells.GetArrayElementAtIndex(x);
                    var rect = new Rect(area.x + x * Step + 2, area.y + y * Step + 2, Step - 4, Step - LabelHeight - 4);
                    if (IsSelected(x, y))
                        EditorGUI.DrawRect(new Rect(rect.x - 2, rect.y - 2, rect.width + 4, rect.height + 4), Color.white);

                    DrawCell(cell, rect, style, smallStyle);

                    var label = new Rect(rect.x, rect.yMax + 2, rect.width, LabelHeight);
                    GUI.Label(label, new Vector2Int(x, y).ToString(), coordinates);
                }
            }
        }

        private void DrawCell(SerializedProperty cell, Rect rect, GUIStyle style, GUIStyle smallStyle)
        {
            int type = GetCellType(cell);
            string altarId = AltarId(cell).stringValue;
            if (type == (int)CellType.Altar && !string.IsNullOrEmpty(altarId))
            {
                DrawAltarCell(altarId, AltarLevel(cell).intValue, rect, smallStyle);
                return;
            }

            EditorGUI.DrawRect(rect, Colors[type]);
            var symbol = type == (int)CellType.Blocked ? Price(cell).intValue.ToString() : Symbols[type];
            GUI.Label(rect, symbol, style);
        }

        private void DrawAltarCell(string id, int level, Rect rect, GUIStyle style)
        {
            var altar = FindAltar(id);
            bool isValid = altar != null && level >= 1 && level <= altar.MaxLevel;
            EditorGUI.DrawRect(rect, isValid ? AltarColor : InvalidColor);

            var content = new Rect(rect.x, rect.y, rect.width, rect.height - LevelHeight);
            var sprite = isValid ? GetAltarSprite(altar, level) : null;
            if (sprite != null)
                DrawSprite(sprite, content);
            else
                GUI.Label(content, id, style);

            var footer = new Rect(rect.x, content.yMax, rect.width, LevelHeight);
            EditorGUI.DrawRect(footer, LevelColor);
            GUI.Label(footer, $"Lv {level}", style);
        }

        internal static void DrawSprite(Sprite sprite, Rect area)
        {
            var source = sprite.rect;
            float scale = Mathf.Min(area.width / source.width, area.height / source.height);
            var size = new Vector2(source.width, source.height) * scale;
            var target = new Rect(area.center - size * 0.5f, size);
            var texture = sprite.texture;
            var coords = new Rect(source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height);
            GUI.DrawTextureWithTexCoords(target, texture, coords);
        }
    }
}
