using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Catalogs
{
    public abstract class EntityConfig : ScriptableObject
    {
        [SerializeField] private string id;

        public string ID => id;
    }
}