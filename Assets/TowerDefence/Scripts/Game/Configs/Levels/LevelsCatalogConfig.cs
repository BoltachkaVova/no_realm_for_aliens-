using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs.Levels
{
    [CreateAssetMenu(fileName = "LevelsCatalogConfig", menuName = "Configs/Levels/LevelsConfig", order = 1)]
    public class LevelsCatalogConfig : ScriptableObject
    {
        [SerializeField] private List<LevelEntry> levels = new List<LevelEntry>();

        public int Count => levels.Count;
        public IReadOnlyList<LevelEntry> Levels => levels;

        public AssetReferenceT<LevelConfig> GetLevel(int number)
        {
            return number >= 1 && number <= levels.Count ? levels[number - 1].Reference : null;
        }

        public AssetReferenceT<LevelConfig> Get(string id)
        {
            var entry = levels.Find(item => item.ID == id);
            if (entry == null)
                Debug.LogError($"[{name}] Id \"{id}\" not found", this);

            return entry?.Reference;
        }

        private void OnValidate()
        {
            var ids = new HashSet<string>();
            for (var i = 0; i < levels.Count; i++)
            {
                var id = levels[i].ID;
                if (string.IsNullOrWhiteSpace(id))
                    Debug.LogError($"[{name}] Level {i + 1} has empty id", this);
                else if (!ids.Add(id))
                    Debug.LogError($"[{name}] Duplicate id \"{id}\"", this);
            }
        }
    }

    [Serializable]
    public class LevelEntry
    {
        [SerializeField] private string id;
        [SerializeField] private AssetReferenceT<LevelConfig> reference;

        public string ID => id;
        public AssetReferenceT<LevelConfig> Reference => reference;
    }
}
