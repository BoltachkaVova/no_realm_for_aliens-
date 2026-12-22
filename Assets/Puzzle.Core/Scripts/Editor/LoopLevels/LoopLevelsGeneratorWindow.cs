using System.IO;
using System.Linq;
using System.Text;
using Puzzle.Core.Scripts.Data.Level;
using Puzzle.Core.Scripts.Editor.Levels;
using UnityEditor;
using UnityEngine;

namespace Puzzle.Core.Scripts.Editor.LoopLevels
{
    public class LoopLevelsGeneratorWindow : EditorWindow
    {
        private const string DefaultSettingsPath =
            "Assets/Puzzle.Core/Scripts/Editor/LoopLevels/LoopLevelsGeneratorSettings.asset";
        private const int PreviewPages = 5;

        private LoopLevelsGeneratorSettings _settings;
        private UnityEditor.Editor _settingsEditor;
        private LevelsGenerate _lastResult;
        private Vector2 _scroll;

        [MenuItem("Tools/Puzzle/Loop Levels Generator")]
        public static void Open()
        {
            GetWindow<LoopLevelsGeneratorWindow>("Loop Levels");
        }

        private void OnEnable()
        {
            _settings = AssetDatabase.LoadAssetAtPath<LoopLevelsGeneratorSettings>(DefaultSettingsPath);
        }

        private void OnDisable()
        {
            if (_settingsEditor != null)
                DestroyImmediate(_settingsEditor);
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawSettings();

            if (_settings != null)
            {
                EditorGUILayout.Space();
                DrawValidationAndGenerate();
                DrawPreview();
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawSettings()
        {
            EditorGUI.BeginChangeCheck();
            _settings = (LoopLevelsGeneratorSettings)EditorGUILayout.ObjectField(
                "Settings", _settings, typeof(LoopLevelsGeneratorSettings), false);
            if (EditorGUI.EndChangeCheck())
                _lastResult = null;

            if (_settings == null)
            {
                EditorGUILayout.HelpBox("Нет ассета настроек.", MessageType.Info);
                if (GUILayout.Button("Create settings with default packs"))
                    CreateSettings();
                return;
            }

            UnityEditor.Editor.CreateCachedEditor(_settings, null, ref _settingsEditor);
            _settingsEditor.OnInspectorGUI();
        }

        private void DrawValidationAndGenerate()
        {
            var errors = _settings.Validate();
            foreach (var error in errors)
                EditorGUILayout.HelpBox(error, MessageType.Error);

            using (new EditorGUI.DisabledScope(errors.Count > 0))
            {
                if (GUILayout.Button("Generate", GUILayout.Height(30)))
                    Generate();
            }
        }

        private void DrawPreview()
        {
            if (_lastResult == null) return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(
                $"Pages: {_lastResult.Levels.Count}, saved to {_settings.OutputPath}",
                EditorStyles.boldLabel);

            var preview = new StringBuilder();
            foreach (var page in _lastResult.Levels.Take(PreviewPages))
                preview.AppendLine($"Page {page.Page}: {string.Join(", ", page.Indexes)}");

            if (_lastResult.Levels.Count > PreviewPages)
                preview.Append("...");

            EditorGUILayout.HelpBox(preview.ToString(), MessageType.None);
        }

        private void Generate()
        {
            _lastResult = LoopLevelsGenerator.Generate(_settings);

            var path = _settings.OutputPath;
            LevelsAddressables.SaveJson(path, JsonUtility.ToJson(_lastResult));

            EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<TextAsset>(path));
            Debug.Log($"[LoopLevels] Generated {_settings.TotalLevels} levels → {path} " +
                      $"(Addressables: {LevelsAddressables.GroupName}/{Path.GetFileNameWithoutExtension(path)})");
        }

        private void CreateSettings()
        {
            _settings = CreateInstance<LoopLevelsGeneratorSettings>();
            _settings.SetDefaultPacks();
            AssetDatabase.CreateAsset(_settings, DefaultSettingsPath);
            AssetDatabase.SaveAssets();
        }
    }
}
