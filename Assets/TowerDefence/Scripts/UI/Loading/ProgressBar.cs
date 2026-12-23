using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Loading
{
    [Serializable]
    public class ProgressBar
    {
        [SerializeField] private Image filler;
        private Tween _tween;

        public Tween TweenProgress => _tween;

        public async UniTask SetTarget(float target, float duration)
        {
            _tween = filler.DOFillAmount(target, duration);
            await _tween.ToUniTask();
        }

        public void ResetFiler()
        {
            filler.fillAmount = 0;
        }
    }
}