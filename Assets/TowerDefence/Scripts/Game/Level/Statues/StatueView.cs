using System;
using TowerDefence.Scripts.Game.Configs.Progression;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    [Serializable]
    public sealed class StatueView
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private StatueLevelView levelView;
        [SerializeField] private StatueProgressView progressView;
        
        [Header("LabelSettings")]
        [SerializeField] private SpriteRenderer label;
        [SerializeField] private Sprite[] labels;

        public void SetStage(Sprite sprite, TypeStatue typeStatue)
        {
            body.sprite = sprite;
            label.sprite = labels[(int)typeStatue];
        }
        
        public void SetLevel(int level) => levelView.SetLevel(level);
        
        public void SetProgress(float progress) => progressView.SetProgress(progress);
        public void AnimateProgress(float progress) => progressView.AnimateProgress(progress);
        public void PlaySpawn() => progressView.PlaySpawn();
        public void SetProgressVisible(bool isVisible) => progressView.SetVisible(isVisible);
    }
}
