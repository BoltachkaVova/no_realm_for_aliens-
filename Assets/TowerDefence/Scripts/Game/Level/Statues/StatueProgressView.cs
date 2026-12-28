using System;
using DG.Tweening;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Statues
{
    [Serializable]
    public sealed class StatueProgressView
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Transform fill;
        [SerializeField, Min(0f)] private float animationDuration = 0.25f;
        
        public void SetVisible(bool isVisible) => root.SetActive(isVisible);

        public void SetProgress(float progress)
        {
            fill.DOKill();
            fill.localScale = new Vector3(Mathf.Clamp01(progress), 1f, 1f);
        }

        public void AnimateProgress(float progress)
        {
            fill.DOKill();
            fill.DOScaleX(Mathf.Clamp01(progress), animationDuration)
                .SetEase(Ease.OutQuad)
                .SetLink(fill.gameObject);
        }

        public void PlaySpawn()
        {
            var target = root.transform;
            target.DOKill(true);
            target.DOPunchScale(target.localScale * 0.2f, animationDuration, 1)
                .SetLink(root);
        }
    }
}