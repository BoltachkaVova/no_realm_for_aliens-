using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Base
{
    public class BaseCell : BasePoolObject
    {
        [SerializeField] private SpriteRenderer background;
        public Vector2Int Position { get; private set; }

        public void Initialize(Vector2Int position, Sprite spriteBackground)
        {
            Position = position;
            background.sprite = spriteBackground;
        }
    }
}