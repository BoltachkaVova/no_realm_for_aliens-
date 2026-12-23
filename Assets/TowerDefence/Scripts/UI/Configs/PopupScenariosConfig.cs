using System;
using System.Collections.Generic;
using System.Linq;
using TowerDefence.Scripts.UI.Base.Popup;
using UnityEngine;

namespace TowerDefence.Scripts.UI.Configs
{
    [CreateAssetMenu(fileName = "PopupScenariosConfig", menuName = "Configs/UI/PopupScenariosConfig", order = 0)]
    public class PopupScenariosConfig : ScriptableObject
    {
        [SerializeField] private PopupScenario[] scenarios;

        private Dictionary<int, TypePopup[]> _byLevel;

        public IReadOnlyList<TypePopup> GetPopups(int levelId)
        {
            _byLevel ??= scenarios.ToDictionary(s => s.LevelId, s => s.Popups);
            return _byLevel.TryGetValue(levelId, out var popups)
                ? popups : Array.Empty<TypePopup>();
        }
    }
    
    
    [Serializable]
    public struct PopupScenario
    {
        public int LevelId;
        public TypePopup[] Popups;  
    }
}