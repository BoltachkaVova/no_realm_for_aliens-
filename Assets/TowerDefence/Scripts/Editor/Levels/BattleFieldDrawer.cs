using System.Linq;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;
using UnityEngine;
using GridLayout = TowerDefence.Scripts.Game.Level.Grid.GridLayout;

namespace TowerDefence.Scripts.Editor.Levels
{
    internal class BattleFieldDrawer
    {
        private enum Border { None, Top, Bottom }

        private const float CameraSize = 5f;
        private const float Aspect = 16f / 9f;
        private const float GrabDistance = 8f;

        private static readonly Rect Screen = new Rect(
            -CameraSize * Aspect, -CameraSize, CameraSize * Aspect * 2f, CameraSize * 2f);

        private static readonly Color BackgroundColor = new Color(.15f, .15f, .18f);
        private static readonly Color OutsideColor = new Color(0f, 0f, 0f, .45f);
        private static readonly Color LineColor = new Color(1f, 1f, 1f, .3f);
        private static readonly Color BuildCellColor = new Color(.2f, .6f, 1f, .35f);
        private static readonly Color TopColor = new Color(.3f, 1f, .4f);
        private static readonly Color BottomColor = new Color(1f, .75f, .2f);

        private readonly SerializedObject _target;
        private Border _dragged;

        public BattleFieldDrawer(SerializedObject target)
        {
            _target = target;
        }

        public void Draw()
        {
            var settings = _target.FindProperty("battleField");
            var top = settings.FindPropertyRelative(nameof(BattleFieldSettings.Top));
            var bottom = settings.FindPropertyRelative(nameof(BattleFieldSettings.Bottom));
            var cellSize = settings.FindPropertyRelative(nameof(BattleFieldSettings.CellSize));

            EditorGUILayout.PropertyField(cellSize);
            cellSize.floatValue = Mathf.Max(BattleFieldSettings.MinCellSize, cellSize.floatValue);

            EditorGUI.BeginChangeCheck();
            float newTop = EditorGUILayout.DelayedFloatField("Top", top.floatValue);
            if (EditorGUI.EndChangeCheck())
                SetTop(top, bottom, cellSize, newTop);

            EditorGUI.BeginChangeCheck();
            float newBottom = EditorGUILayout.DelayedFloatField("Bottom", bottom.floatValue);
            if (EditorGUI.EndChangeCheck())
                SetBottom(top, bottom, cellSize, newBottom);

            var field = new BattleFieldSettings
            {
                Top = top.floatValue,
                Bottom = bottom.floatValue,
                CellSize = cellSize.floatValue
            };
            EditorGUILayout.LabelField($"Rows: {field.Rows}  ·  Drag the lines to move the borders",
                EditorStyles.miniLabel);

            var area = GUILayoutUtility.GetAspectRect(Aspect);
            HandleMouse(area, top, bottom, cellSize);
            if (Event.current.type != EventType.Repaint) return;

            GUI.BeginClip(area);
            DrawPreview(new Rect(Vector2.zero, area.size), field);
            GUI.EndClip();
        }

        private void HandleMouse(Rect area, SerializedProperty top, SerializedProperty bottom,
            SerializedProperty cellSize)
        {
            var e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);
            var type = e.GetTypeForControl(id);
            float topY = ToGuiY(area, top.floatValue);
            float bottomY = ToGuiY(area, bottom.floatValue);

            EditorGUIUtility.AddCursorRect(GetGrabRect(area, topY), MouseCursor.ResizeVertical);
            EditorGUIUtility.AddCursorRect(GetGrabRect(area, bottomY), MouseCursor.ResizeVertical);

            if (type == EventType.MouseDown && e.button == 0 && area.Contains(e.mousePosition))
            {
                float topDistance = Mathf.Abs(e.mousePosition.y - topY);
                float bottomDistance = Mathf.Abs(e.mousePosition.y - bottomY);
                if (Mathf.Min(topDistance, bottomDistance) > GrabDistance) return;

                _dragged = topDistance <= bottomDistance ? Border.Top : Border.Bottom;
                GUIUtility.hotControl = id;
                GUIUtility.keyboardControl = 0;
                e.Use();
            }
            else if (GUIUtility.hotControl == id && type == EventType.MouseDrag)
            {
                float value = Mathf.Lerp(Screen.yMax, Screen.yMin, (e.mousePosition.y - area.y) / area.height);
                value = Mathf.Round(value * 20f) / 20f;
                if (_dragged == Border.Top)
                    SetTop(top, bottom, cellSize, value);
                else
                    SetBottom(top, bottom, cellSize, value);

                e.Use();
            }
            else if (GUIUtility.hotControl == id && type == EventType.MouseUp)
            {
                GUIUtility.hotControl = 0;
                _dragged = Border.None;
                e.Use();
            }
        }

        private static void SetTop(SerializedProperty top, SerializedProperty bottom,
            SerializedProperty cellSize, float value)
        {
            top.floatValue = Mathf.Max(bottom.floatValue + cellSize.floatValue, Mathf.Min(value, Screen.yMax));
        }

        private static void SetBottom(SerializedProperty top, SerializedProperty bottom,
            SerializedProperty cellSize, float value)
        {
            bottom.floatValue = Mathf.Min(top.floatValue - cellSize.floatValue, Mathf.Max(value, Screen.yMin));
        }

        private void DrawPreview(Rect area, BattleFieldSettings field)
        {
            EditorGUI.DrawRect(area, BackgroundColor);

            var config = (LevelConfig)_target.targetObject;
            DrawLevel(area, config);

            float left = Screen.xMin;
            if (config.GridSettings.Rows.Length > 0 && config.ViewSettings?.cellsViewSettings != null)
                left = DrawBuildCells(area, config);

            float topY = ToGuiY(area, field.Top);
            float bottomY = ToGuiY(area, field.Bottom);
            EditorGUI.DrawRect(Rect.MinMaxRect(area.x, area.y, area.xMax, topY), OutsideColor);
            EditorGUI.DrawRect(Rect.MinMaxRect(area.x, bottomY, area.xMax, area.yMax), OutsideColor);

            DrawCells(area, field, left);
            EditorGUI.DrawRect(new Rect(area.x, topY - 1f, area.width, 3f), TopColor);
            EditorGUI.DrawRect(new Rect(area.x, bottomY - 1f, area.width, 3f), BottomColor);
        }

        private static void DrawLevel(Rect area, LevelConfig config)
        {
            var prefab = config.ViewSettings?.levelPrefab?.editorAsset;
            if (prefab == null) return;

            var renderers = prefab.GetComponentsInChildren<SpriteRenderer>()
                .Where(item => item.enabled && item.sprite != null)
                .OrderBy(item => SortingLayer.GetLayerValueFromID(item.sortingLayerID))
                .ThenBy(item => item.sortingOrder);

            foreach (var renderer in renderers)
                DrawSprite(area, renderer);
        }

        private static void DrawSprite(Rect area, SpriteRenderer renderer)
        {
            var sprite = renderer.sprite;
            var center = renderer.transform.TransformPoint(sprite.bounds.center);
            var size = Vector3.Scale(sprite.bounds.size, renderer.transform.lossyScale);
            var world = new Rect(center.x - Mathf.Abs(size.x) * 0.5f, center.y - Mathf.Abs(size.y) * 0.5f,
                Mathf.Abs(size.x), Mathf.Abs(size.y));

            var texture = sprite.texture;
            var source = sprite.rect;
            var coords = new Rect(source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height);
            if (renderer.flipX ^ size.x < 0f)
                coords = new Rect(coords.xMax, coords.y, -coords.width, coords.height);
            if (renderer.flipY ^ size.y < 0f)
                coords = new Rect(coords.x, coords.yMax, coords.width, -coords.height);

            var color = GUI.color;
            GUI.color = renderer.color;
            GUI.DrawTextureWithTexCoords(ToGui(area, world), texture, coords);
            GUI.color = color;
        }

        private static float DrawBuildCells(Rect area, LevelConfig config)
        {
            var view = config.ViewSettings.cellsViewSettings;
            var layout = new GridLayout(config.GridSettings, view, Screen);
            var size = view.CellSize * layout.Scale;
            var rows = config.GridSettings.Rows;

            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].Cells.Length; x++)
                {
                    if (rows[y].Cells[x].Type == CellType.Empty) continue;

                    var center = layout.RootPosition
                                 + (Vector2)layout.GetLocalPosition(new Vector2Int(x, y)) * layout.Scale;
                    EditorGUI.DrawRect(ToGui(area, new Rect(center - size * 0.5f, size)), BuildCellColor);
                }
            }

            return layout.RootPosition.x - size.x * 0.5f;
        }

        private static void DrawCells(Rect area, BattleFieldSettings field, float left)
        {
            float half = field.CellSize * 0.5f;
            float top = ToGuiY(area, field.GetRowY(0) + half);
            float bottom = ToGuiY(area, field.GetRowY(field.Rows - 1) - half);
            float leftX = ToGuiX(area, left);

            for (int row = 0; row <= field.Rows; row++)
            {
                float y = ToGuiY(area, field.GetRowY(row) + half);
                EditorGUI.DrawRect(new Rect(leftX, y, area.xMax - leftX, 1f), LineColor);
            }

            for (float x = left; x <= Screen.xMax; x += field.CellSize)
                EditorGUI.DrawRect(new Rect(ToGuiX(area, x), top, 1f, bottom - top), LineColor);
        }

        private static Rect GetGrabRect(Rect area, float y) =>
            new Rect(area.x, y - GrabDistance, area.width, GrabDistance * 2f);

        private static float ToGuiX(Rect area, float x) =>
            area.x + (x - Screen.xMin) / Screen.width * area.width;

        private static float ToGuiY(Rect area, float y) =>
            area.y + (Screen.yMax - y) / Screen.height * area.height;

        private static Rect ToGui(Rect area, Rect world) =>
            Rect.MinMaxRect(ToGuiX(area, world.xMin), ToGuiY(area, world.yMax),
                ToGuiX(area, world.xMax), ToGuiY(area, world.yMin));
    }
}
