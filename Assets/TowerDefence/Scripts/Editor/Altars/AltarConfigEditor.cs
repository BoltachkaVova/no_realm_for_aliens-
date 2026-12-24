using System.Linq;
using TowerDefence.Scripts.Editor.Levels;
using TowerDefence.Scripts.Game.Configs.Altar;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Altars
{
    [CustomEditor(typeof(AltarConfig))]
    public class AltarConfigEditor : UnityEditor.Editor
    {
        private const int GridSize = 5;
        private const int Step = 64;
        private const int LabelHeight = 14;

        private static readonly Vector2Int AltarPoint = new Vector2Int(0, GridSize / 2);
        private static readonly Color EmptyColor = new Color(.22f, .22f, .25f);
        private static readonly Color AltarColor = new Color(.85f, .55f, .1f);
        private static readonly Color AltarPlaceColor = new Color(.5f, .36f, .2f);
        private static readonly Color WeakColor = new Color(.16f, .38f, .3f);
        private static readonly Color StrongColor = new Color(.15f, .75f, .4f);

        private int _level = 1;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script");
            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Energy Preview", EditorStyles.boldLabel);

            var altar = (AltarConfig)target;
            if (altar.MaxLevel == 0)
            {
                EditorGUILayout.HelpBox("Add a level", MessageType.Info);
                return;
            }

            _level = Mathf.Clamp(_level, 1, altar.MaxLevel);
            var labels = Enumerable.Range(1, altar.MaxLevel).Select(level => $"Lv {level}").ToArray();
            _level = GUILayout.Toolbar(_level - 1, labels) + 1;

            var rays = altar.GetLevel(_level).Rays ?? new EnergyRay[0];
            var energy = new float[GridSize, GridSize];
            var arrows = new string[GridSize, GridSize];
            foreach (var ray in rays)
                ApplyRay(ray, energy, arrows);

            var area = GUILayoutUtility.GetRect(GridSize * Step, GridSize * Step, GUILayout.ExpandWidth(false));
            if (Event.current.type == EventType.Repaint)
                DrawGrid(area, altar, energy, arrows);

            EditorGUILayout.LabelField("Number: energy per second  ·  Bottom: offset from the altar",
                EditorStyles.miniLabel);
            DrawWarnings(rays);
        }

        private static void ApplyRay(EnergyRay ray, float[,] energy, string[,] arrows)
        {
            if (ray.Direction == EnergyDirection.All)
            {
                for (int y = 0; y < GridSize; y++)
                for (int x = 0; x < GridSize; x++)
                    AddEnergy(new Vector2Int(x, y), ray, energy, arrows);
                return;
            }

            var step = GetStep(ray.Direction);
            for (var point = GetStart(ray); IsInside(point); point += step)
                AddEnergy(point, ray, energy, arrows);
        }

        private static bool HasTargets(EnergyRay ray)
        {
            var arrows = new string[GridSize, GridSize];
            ApplyRay(ray, new float[GridSize, GridSize], arrows);
            return arrows.Cast<string>().Any(arrow => arrow != null);
        }

        private static void AddEnergy(Vector2Int point, EnergyRay ray, float[,] energy, string[,] arrows)
        {
            if (point.x == AltarPoint.x) return;

            energy[point.x, point.y] += ray.EnergyPerSecond;
            arrows[point.x, point.y] += GetArrow(ray.Direction);
        }

        private static Vector2Int GetStart(EnergyRay ray) =>
            AltarPoint + ray.StartOffset;

        private static bool IsInside(Vector2Int point) =>
            point.x >= 0 && point.x < GridSize && point.y >= 0 && point.y < GridSize;

        private static Vector2Int GetStep(EnergyDirection direction) => direction switch
        {
            EnergyDirection.Right => new Vector2Int(1, 0),
            EnergyDirection.UpRight => new Vector2Int(1, -1),
            EnergyDirection.DownRight => new Vector2Int(1, 1),
            _ => throw new System.ArgumentOutOfRangeException(nameof(direction), direction, null)
        };

        private static string GetArrow(EnergyDirection direction) => direction switch
        {
            EnergyDirection.Right => "→",
            EnergyDirection.UpRight => "↗",
            EnergyDirection.DownRight => "↘",
            _ => "●"
        };

        private void DrawGrid(Rect area, AltarConfig altar, float[,] energy, string[,] arrows)
        {
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                clipping = TextClipping.Clip,
                padding = new RectOffset()
            };
            style.normal.textColor = Color.white;
            var coordinates = new GUIStyle(style) { fontSize = 9, fontStyle = FontStyle.Normal };
            float max = energy.Cast<float>().Max();

            for (int y = 0; y < GridSize; y++)
            {
                for (int x = 0; x < GridSize; x++)
                {
                    var rect = new Rect(area.x + x * Step + 1, area.y + y * Step + 1, Step - 2, Step - 2);
                    if (x == AltarPoint.x && y == AltarPoint.y)
                    {
                        DrawAltar(rect, altar, style);
                        continue;
                    }

                    bool isCharged = arrows[x, y] != null;
                    var color = isCharged
                        ? Color.Lerp(WeakColor, StrongColor, max > 0f ? energy[x, y] / max : 0f)
                        : x == AltarPoint.x ? AltarPlaceColor : EmptyColor;
                    EditorGUI.DrawRect(rect, color);

                    var content = new Rect(rect.x, rect.y, rect.width, rect.height - LabelHeight);
                    if (isCharged)
                        GUI.Label(content, $"{arrows[x, y]}\n{energy[x, y]:0.##}", style);

                    var label = new Rect(rect.x, content.yMax, rect.width, LabelHeight);
                    GUI.Label(label, $"{x - AltarPoint.x}, {y - AltarPoint.y}", coordinates);
                }
            }
        }

        private void DrawAltar(Rect rect, AltarConfig altar, GUIStyle style)
        {
            EditorGUI.DrawRect(rect, AltarColor);
            var sprite = LevelConfigEditor.GetAltarSprite(altar, _level);
            if (sprite != null)
                LevelConfigEditor.DrawSprite(sprite, rect);
            else
                GUI.Label(rect, "Altar", style);
        }

        private static void DrawWarnings(EnergyRay[] rays)
        {
            if (rays.Length == 0)
                EditorGUILayout.HelpBox("This level has no rays", MessageType.Info);

            for (int i = 0; i < rays.Length; i++)
            {
                if (rays[i].EnergyPerSecond <= 0f)
                    EditorGUILayout.HelpBox($"Ray {i}: Energy Per Second is 0", MessageType.Warning);

                if (!HasTargets(rays[i]))
                    EditorGUILayout.HelpBox($"Ray {i}: charges no hero cells", MessageType.Warning);
            }
        }
    }
}
