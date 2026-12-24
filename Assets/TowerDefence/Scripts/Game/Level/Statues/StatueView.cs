using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    [Serializable]
    public sealed class StatueView
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private StatueLevelView levelView = new();

        public void SetStage(Sprite sprite) => body.sprite = sprite;
        public void SetLevel(int level) => levelView.SetLevel(level);
    }
}
