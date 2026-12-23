using Cysharp.Threading.Tasks;
using DG.Tweening;
using TowerDefence.Scripts.UI.Base.Windows;
using UnityEngine;

namespace TowerDefence.Scripts.UI.Loading
{
    public class LoadingWindow : BaseWindow
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private ProgressBar progressBar;

        public void Loading()
        {
            if (gameObject.activeSelf) return;
            canvasGroup.alpha = 1;
            progressBar.ResetFiler();
            
            gameObject.SetActive(true);
            progressBar.SetTarget(0.8f, 0.4f).Forget();
        }

        public void LoadingNextLevel()
        {
            
        }

        public async UniTask Complete(float progressDuration = 2f)
        {
            if (!gameObject.activeSelf) return;
            progressBar.TweenProgress?.Complete();
            
            await progressBar.SetTarget(1, progressDuration);
            await canvasGroup.DOFade(0, 0.05f);
            
            progressBar.TweenProgress?.Kill();
            gameObject.SetActive(false);
        }
    }
}