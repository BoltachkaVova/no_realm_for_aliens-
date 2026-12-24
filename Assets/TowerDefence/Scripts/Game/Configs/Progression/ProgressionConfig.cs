using System;
using TowerDefence.Scripts.Game.Configs.Catalogs;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Configs.Progression
{
    public abstract class ProgressionConfig<TLevel, TStage> : EntityConfig
        where TLevel : class where TStage : BaseStage
    {
        [SerializeField] private TLevel[] levels;
        [SerializeField] private TStage[] stages;

        public int MaxLevel => levels?.Length ?? 0;
        public int StageCount => stages?.Length ?? 0;

        public TLevel GetLevel(int level)
        {
            ValidateLevel(level);

            return levels[level - 1];
        }

        public TStage GetStage(int level)
        {
            return stages[GetStageIndex(level)];
        }

        public int GetStageIndex(int level)
        {
            ValidateLevel(level);

            for (var i = StageCount - 1; i >= 0; i--)
            {
                if (level >= stages[i].FromLevel)
                    return i;
            }

            throw new InvalidOperationException(
                $"[{name}] Stage not found for level {level}");
        }

        public bool IsMaxLevel(int level)
        {
            return level >= MaxLevel;
        }

        private void ValidateLevel(int level)
        {
            if (level < 1 || level > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(level),
                    level,
                    $"[{name}] Expected level between 1 and {MaxLevel}");
            }
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (MaxLevel == 0 || StageCount == 0)
                return;

            var previousLevel = 0;

            for (var i = 0; i < StageCount; i++)
            {
                var stage = stages[i];

                if (stage == null)
                {
                    Debug.LogError($"[{name}] Stage {i} is null", this);
                    continue;
                }

                if (i == 0 && stage.FromLevel != 1)
                {
                    Debug.LogError(
                        $"[{name}] First stage must start at level 1", this);
                }

                if (stage.FromLevel <= previousLevel)
                {
                    Debug.LogError(
                        $"[{name}] Stages must be sorted by FromLevel", this);
                }

                if (stage.FromLevel > MaxLevel)
                {
                    Debug.LogError(
                        $"[{name}] Stage exceeds max level", this);
                }

                previousLevel = stage.FromLevel;
            }
        }
#endif
    }
}