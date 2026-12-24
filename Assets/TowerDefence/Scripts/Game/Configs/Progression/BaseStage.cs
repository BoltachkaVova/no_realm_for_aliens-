using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Progression
{
    [Serializable]
    public abstract class BaseStage
    {
        [Min(1)] public int FromLevel = 1;
    }
}