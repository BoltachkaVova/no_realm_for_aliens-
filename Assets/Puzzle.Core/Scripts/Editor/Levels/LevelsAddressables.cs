using System.IO;
using System.Linq;
using Puzzle.Core.Scripts.Data.Level;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Puzzle.Core.Scripts.Editor.Levels
{
    public static class LevelsAddressables
    {
        public const string GroupName = "Levels";
        public const string LevelsFolder = "Assets/Puzzle.Core/Levels";
        private const string LevelPrefix = "Level_";

        public static string SaveLevel(int number, LevelData data)
        {
            var path = $"{LevelsFolder}/{LevelPrefix}{number}.json";
            SaveJson(path, JsonUtility.ToJson(data, true));
            return path;
        }

        public static void SaveJson(string path, string json)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, json);
            AssetDatabase.ImportAsset(path);

            Register(path, Path.GetFileNameWithoutExtension(path));
            AssetDatabase.SaveAssets();
        }

        public static int GetNextLevelNumber()
        {
            if (!Directory.Exists(LevelsFolder))
                return 1;

            var numbers = Directory.GetFiles(LevelsFolder, $"{LevelPrefix}*.json")
                .Select(Path.GetFileNameWithoutExtension)
                .Select(name => int.TryParse(name.Substring(LevelPrefix.Length), out var n) ? n : 0);

            return numbers.DefaultIfEmpty(0).Max() + 1;
        }

        [MenuItem("Tools/Puzzle/Levels/Create Next Level")]
        public static void CreateNextLevel()
        {
            var number = GetNextLevelNumber();
            var data = new LevelData { Level = new Level { LevelID = number } };
            var path = SaveLevel(number, data);

            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            Debug.Log($"[Levels] Created {path}");
        }

        [MenuItem("Tools/Puzzle/Levels/Register All In Addressables")]
        public static void RegisterAll()
        {
            if (!Directory.Exists(LevelsFolder))
            {
                Debug.LogWarning($"[Levels] Folder not found: {LevelsFolder}");
                return;
            }

            var count = 0;
            foreach (var file in Directory.GetFiles(LevelsFolder, "*.json"))
            {
                var path = file.Replace('\\', '/');
                if (Register(path, Path.GetFileNameWithoutExtension(path)))
                    count++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[Levels] Registered {count} files in group \"{GroupName}\"");
        }

        private static bool Register(string assetPath, string address)
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                Debug.LogError("[Levels] Addressables settings not found");
                return false;
            }

            var group = settings.FindGroup(GroupName);
            if (group == null)
            {
                Debug.LogError($"[Levels] Addressables group \"{GroupName}\" not found");
                return false;
            }

            var guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrEmpty(guid))
            {
                Debug.LogError($"[Levels] Asset not imported: {assetPath}");
                return false;
            }

            var entry = settings.CreateOrMoveEntry(guid, group, false, false);
            entry.SetAddress(address, false);
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true, true);
            return true;
        }
    }
}
