using System.Collections.Generic;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Catalogs
{
    public abstract class Catalog<T> : ScriptableObject where T : EntityConfig
    {
        [SerializeField] private List<T> items = new List<T>();

        public IReadOnlyList<T> Items => items;
        
        public T Get(string id)
        {
            var config = items.Find(item => item != null && item.ID == id);
            if (config == null)
                Debug.LogError($"[{name}] Id \"{id}\" not found", this);

            return config;
        }

        private void OnValidate()
        {
            var ids = new HashSet<string>();
            foreach (var item in items)
            {
                if (item == null) continue;

                if (string.IsNullOrWhiteSpace(item.ID))
                    Debug.LogError($"[{name}] {item.name} has empty id", item);
                else if (!ids.Add(item.ID))
                    Debug.LogError($"[{name}] Duplicate id \"{item.ID}\"", item);
            }
        }
    }
}