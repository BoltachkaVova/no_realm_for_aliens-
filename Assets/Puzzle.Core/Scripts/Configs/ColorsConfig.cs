using System;
using System.Linq;
using Puzzle.Core.Scripts.Data.Level;
using UnityEngine;

namespace Puzzle.Core.Scripts.Configs
{
    [CreateAssetMenu(fileName = "ColorsConfig", menuName = "Configs/Game/ColorsConfig", order = 0)]
    public class ColorsConfig : ScriptableObject
    {
        [SerializeField] private ColorsSettings[] settings;

        public Color GetColor(TypeColor typeColor)
        {
            var colorsSettings = settings.FirstOrDefault(o => o.Type == typeColor);
            return colorsSettings?.Color ?? Color.gold;
        }
    }
    
    [Serializable]
    public class ColorsSettings
    {
        public TypeColor Type;
        public Color Color;
    }
}