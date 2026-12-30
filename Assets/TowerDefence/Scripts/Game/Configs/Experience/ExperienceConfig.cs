using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Experience
{
    [CreateAssetMenu(fileName = "ExperienceConfig",
        menuName = "Configs/Experience/ExperienceConfig")]
    public class ExperienceConfig : ScriptableObject
    {
        [SerializeField] private ExperienceReward[] rewards;

        public int GetReward(ExperienceType type, string id)
        {
            foreach (var reward in rewards)
                if (reward.Type == type && reward.Id == id)
                    return reward.Experience;

            Debug.LogError($"[{name}] No reward: {type} \"{id}\"", this);
            return 0;
        }
    }

    [Serializable]
    public class ExperienceReward
    {
        public ExperienceType Type;
        public string Id;
        [Min(0)] public int Experience;
    }

    public enum ExperienceType
    {
        EnemyKill,
        StatueUpgrade
    }
}