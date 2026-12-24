using System.IO;
using System.Linq;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Configs.Levels;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Levels
{
    public static class LevelsAddressables
    {
        public const string GroupName = "Levels";
        public const string LevelsFolder = "Assets/TowerDefence/Configs/Levels";
        private const string LevelsCatalogPath = "Assets/TowerDefence/Resources/GameConfigs/Catalogs/LevelsCatalogConfig.asset";
        private const string LevelPrefix = "Level_";

        public static int GetNextLevelNumber()
        {
            return GetLevelPaths().Select(GetNumber).DefaultIfEmpty(0).Max() + 1;
        }

        [MenuItem("Tools/Tower Defence/Levels/Create Next Level")]
        public static void CreateNextLevel()
        {
            Directory.CreateDirectory(LevelsFolder);

            var path = $"{LevelsFolder}/{LevelPrefix}{GetNextLevelNumber()}.asset";
            var level = ScriptableObject.CreateInstance<LevelConfig>();
            AssetDatabase.CreateAsset(level, path);

            Register(path);
            AssetDatabase.SaveAssets();

            Selection.activeObject = level;
            EditorGUIUtility.PingObject(level);
            Debug.Log($"[Levels] Created {path}");
        }

        [MenuItem("Tools/Tower Defence/Levels/Register All Levels")]
        public static void RegisterAll()
        {
            var count = GetLevelPaths().OrderBy(GetNumber).Count(Register);

            AssetDatabase.SaveAssets();
            Debug.Log($"[Levels] Registered {count} levels in group \"{GroupName}\" and LevelsCatalogConfig");
        }

        private static string[] GetLevelPaths()
        {
            if (!Directory.Exists(LevelsFolder))
                return new string[0];

            return Directory.GetFiles(LevelsFolder, $"{LevelPrefix}*.asset")
                .Select(file => file.Replace('\\', '/'))
                .ToArray();
        }

        private static int GetNumber(string path)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            return int.TryParse(name.Substring(LevelPrefix.Length), out var number) ? number : 0;
        }

        private static bool Register(string assetPath)
        {
            var guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrEmpty(guid))
            {
                Debug.LogError($"[Levels] Asset not imported: {assetPath}");
                return false;
            }

            var levelName = Path.GetFileNameWithoutExtension(assetPath);
            return AddToAddressables(guid, levelName) && AddToCatalog(guid, levelName.ToLowerInvariant());
        }

        private static bool AddToAddressables(string guid, string address)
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

            var entry = settings.CreateOrMoveEntry(guid, group, false, false);
            entry.SetAddress(address, false);
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true, true);
            return true;
        }

        private static bool AddToCatalog(string guid, string id)
        {
            var config = AssetDatabase.LoadAssetAtPath<LevelsCatalogConfig>(LevelsCatalogPath);
            if (config == null)
            {
                Debug.LogError($"[Levels] LevelsCatalogConfig not found: {LevelsCatalogPath}");
                return false;
            }

            var serialized = new SerializedObject(config);
            var levels = serialized.FindProperty("levels");
            for (var i = 0; i < levels.arraySize; i++)
            {
                if (GetGuidProperty(levels, i).stringValue == guid)
                    return true;
            }

            levels.arraySize++;
            var index = levels.arraySize - 1;
            levels.GetArrayElementAtIndex(index).FindPropertyRelative("id").stringValue = id;
            GetGuidProperty(levels, index).stringValue = guid;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return true;
        }

        private static SerializedProperty GetGuidProperty(SerializedProperty levels, int index)
        {
            return levels.GetArrayElementAtIndex(index).FindPropertyRelative("reference.m_AssetGUID");
        }
    }
}
