using DG.Tweening;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Units
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Transform fill;
        [SerializeField, Min(0f)] private float animationDuration = 0.2f;

        public void ResetBar()
        {
            fill.DOKill();
            fill.localScale = Vector3.one;
            Hide();
        }

        public void SetProgress(float progress)
        {
            gameObject.SetActive(true);

            fill.DOKill();
            fill.DOScaleX(Mathf.Clamp01(progress), animationDuration)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}