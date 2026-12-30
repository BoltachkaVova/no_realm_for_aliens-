using TowerDefence.Scripts.Game.Configs.Units;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Units
{
    internal readonly struct UnitPower
    {
        public readonly float Health;
        public readonly float Dps;

        public float Value => Mathf.Sqrt(Health * Dps);

        public UnitPower(float health, float dps)
        {
            Health = health;
            Dps = dps;
        }

        public static UnitPower Get(UnitLevel level) =>
            new UnitPower(level.HP, level.Damage * level.AttackSpeed);

        public static UnitPower operator +(UnitPower a, UnitPower b) =>
            new UnitPower(a.Health + b.Health, a.Dps + b.Dps);

        public override string ToString() => $"HP: {Health:0}  ·  DPS: {Dps:0.#}  ·  Power: {Value:0}";
    }
}
