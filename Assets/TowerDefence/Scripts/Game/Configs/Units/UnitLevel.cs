using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Units
{
    [Serializable]
    public class UnitLevel
    {
        [Min(1)] public int HP = 100;
        [Min(1)] public int Damage = 10;

        [Min(0.1f)] public float AttackSpeed = 1f;
        [Min(1)] public float AttackRange = 1f;
        [Min(0)] public int AttackRows = 1;
        [Min(0.1f)] public float MoveSpeed = 1f;
    }
}