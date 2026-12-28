using System;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    [Serializable]
    public sealed class StatueLevelView
    {
        [SerializeField] private SpriteRenderer firstDigit;
        [SerializeField] private SpriteRenderer secondDigit;

        [Header("settings")]
        [SerializeField] private Sprite[] digits = new Sprite[10];
        [SerializeField, Min(0f)] private float spacing = 0.05f;

        public void SetLevel(int level)
        {
            if (level < 1 || level > 99)
                throw new ArgumentOutOfRangeException(nameof(level));

            
            var twoDigits = level >= 10;
            
            secondDigit.gameObject.SetActive(twoDigits);
            firstDigit.sprite = digits[twoDigits ? level / 10 : level];

            if (!twoDigits)
            {
                firstDigit.transform.localPosition = Vector3.zero;
                return;
            }

            secondDigit.sprite = digits[level % 10];
            
            var leftWidth = firstDigit.sprite.bounds.size.x;
            var rightWidth = secondDigit.sprite.bounds.size.x;
            
            firstDigit.transform.localPosition = Vector3.left * ((rightWidth + spacing) * 0.5f);
            secondDigit.transform.localPosition = Vector3.right * ((leftWidth + spacing) * 0.5f);
        }
    }
}
