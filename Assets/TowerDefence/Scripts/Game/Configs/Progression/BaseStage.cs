using System;
using TowerDefence.Scripts.Game.Level.Statues;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Progression
{
    [Serializable]
    public abstract class BaseStage
    {
        [Min(1)] public int FromLevel = 1;
        public TypeStatue TypeStatue;
    }
}