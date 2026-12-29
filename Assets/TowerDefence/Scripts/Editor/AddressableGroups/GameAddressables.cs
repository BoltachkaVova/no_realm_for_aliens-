using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TowerDefence.Scripts.Game.Level.Base;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using BundleMode = UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema.BundlePackingMode;

namespace TowerDefence.Scripts.Editor.AddressableGroups
{
    public static class GameAddressables
    {
        private const string PrefabsFolder = "Assets/TowerDefence/Prefabs/Game/";
        private const string SharedGroup = "Game-Shared";
        private const string OldGameGroup = "GamePrefabs";
        private const string OldPopupsGroup = "UIPrefabs";
        private const string PopupsGroup = "UI-Popups";
        private const string TemplateSuffix = "_";

        private static readonly (string folder, string group, BundleMode mode)[] Rules =
        {
            ("LevelsView", "Game-Levels", BundleMode.PackSeparately),
            ("Cells", "Game-Cells", BundleMode.PackTogether),
            ("Obstacle", "Game-Cells", BundleMode.PackTogether),
            ("Altars", "Game-Altars", BundleMode.PackTogether),
            ("Statues", "Game-Statues", BundleMode.PackTogether),
            ("Units/Heroes", "Game-Heroes", BundleMode.PackSeparately),
            ("Units/Enemies", "Game-Enemies", BundleMode.PackSeparately)
        };

        [MenuItem("Tools/Tower Defence/Addressables/Sort Game Prefabs")]
        public static void Sort()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                Debug.LogError("[Addressables] Settings not found");
                return;
            }

            RenamePopupsGroup(settings);

            var bundlesByAsset = new Dictionary<string, HashSet<string>>();
            int count = 0;

            foreach (var (folder, groupName, mode) in Rules)
            {
                var group = GetGroup(settings, groupName, mode);
                foreach (string path in GetPrefabs(PrefabsFolder + folder))
                {
                    AddEntry(settings, group, path);
                    CollectDependencies(path, IsSeparate(group) ? path : groupName, bundlesByAsset);
                    count++;
                }
            }

            int sharedCount = AddShared(settings, bundlesByAsset);
            RemoveOldGroup(settings);

            settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Addressables] Sorted {count} prefabs, shared assets: {sharedCount}");
        }

        private static AddressableAssetGroup GetGroup(AddressableAssetSettings settings,
            string name, BundleMode mode)
        {
            var group = settings.FindGroup(name);
            if (group != null) return group;

            group = settings.CreateGroup(name, false, false, true, settings.DefaultGroup.Schemas);
            var schema = group.GetSchema<BundledAssetGroupSchema>();
            schema.BundleMode = mode;
            EditorUtility.SetDirty(schema);
            return group;
        }

        private static bool IsSeparate(AddressableAssetGroup group)
        {
            return group.GetSchema<BundledAssetGroupSchema>().BundleMode == BundleMode.PackSeparately;
        }

        private static IEnumerable<string> GetPrefabs(string folder)
        {
            return AssetDatabase.FindAssets("t:Prefab", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(IsGamePrefab)
                .OrderBy(path => path);
        }

        private static bool IsGamePrefab(string path)
        {
            if (Path.GetFileNameWithoutExtension(path).EndsWith(TemplateSuffix, StringComparison.Ordinal))
                return false;

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return prefab.TryGetComponent<BasePoolObject>(out _)
                   || prefab.TryGetComponent<BaseLevelView>(out _);
        }

        private static void AddEntry(AddressableAssetSettings settings,
            AddressableAssetGroup group, string path)
        {
            string guid = AssetDatabase.AssetPathToGUID(path);
            bool isNew = settings.FindAssetEntry(guid) == null;
            var entry = settings.CreateOrMoveEntry(guid, group, false, false);
            if (isNew)
                entry.SetAddress(Path.GetFileNameWithoutExtension(path), false);
        }

        private static void CollectDependencies(string path, string bundle,
            Dictionary<string, HashSet<string>> bundlesByAsset)
        {
            foreach (string asset in AssetDatabase.GetDependencies(path, true))
            {
                if (!CanBeShared(asset)) continue;

                if (!bundlesByAsset.TryGetValue(asset, out var bundles))
                    bundlesByAsset[asset] = bundles = new HashSet<string>();
                bundles.Add(bundle);
            }
        }

        private static bool CanBeShared(string path)
        {
            if (!path.StartsWith("Assets/", StringComparison.Ordinal)
                || path.Contains("/Resources/")
                || path.Contains("/Editor/"))
                return false;

            var type = AssetDatabase.GetMainAssetTypeAtPath(path);
            return type != null && (typeof(Texture).IsAssignableFrom(type)
                                    || type == typeof(Shader)
                                    || type == typeof(Material));
        }

        private static int AddShared(AddressableAssetSettings settings,
            Dictionary<string, HashSet<string>> bundlesByAsset)
        {
            var shared = bundlesByAsset
                .Where(item => item.Value.Count > 1)
                .Select(item => item.Key)
                .OrderBy(path => path)
                .ToArray();

            var group = GetGroup(settings, SharedGroup, BundleMode.PackTogether);
            foreach (var entry in group.entries.Where(entry => !shared.Contains(entry.AssetPath)).ToArray())
                settings.RemoveAssetEntry(entry.guid, false);

            foreach (string path in shared)
                AddEntry(settings, group, path);

            return shared.Length;
        }

        private static void RenamePopupsGroup(AddressableAssetSettings settings)
        {
            var group = settings.FindGroup(OldPopupsGroup);
            if (group != null && settings.FindGroup(PopupsGroup) == null)
                group.Name = PopupsGroup;
        }

        private static void RemoveOldGroup(AddressableAssetSettings settings)
        {
            var group = settings.FindGroup(OldGameGroup);
            if (group == null) return;

            if (group.entries.Count > 0)
            {
                Debug.LogWarning($"[Addressables] \"{OldGameGroup}\" still has assets: "
                                 + string.Join(", ", group.entries.Select(entry => entry.address)));
                return;
            }

            settings.RemoveGroup(group);
        }
    }
}
