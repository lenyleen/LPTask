using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Lenyk.CalculatorRealization.Presentation.UI
{
    public class LoadCurtain : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private float _duration = 1f;

        private Tweener _fadeInTweener;
        private Tweener _fadeOutTweener; 

        private void Awake()
        {
            _fadeInTweener = _canvasGroup.DOFade(1f, _duration)
                .SetEase(Ease.InOutQuad)
                .SetAutoKill(false)
                .Pause();

            _fadeOutTweener = _canvasGroup.DOFade(0f, _duration)
                .SetEase(Ease.InOutQuad)
                .SetAutoKill(false)
                .Pause();
        }

        public async UniTask FadeInAsync()
        {
            _canvas.enabled = true;
            _fadeInTweener.Restart();
            await _fadeInTweener.AsyncWaitForCompletion()
                .AsUniTask();
        }

        public async UniTask FadeOutAsync()
        {
            _fadeOutTweener.Restart();
            await _fadeOutTweener.AsyncWaitForCompletion()
                .AsUniTask();
            
            _canvas.enabled = false;
        }

        private void OnDestroy()
        {
            _fadeInTweener?.Kill();
            _fadeOutTweener?.Kill();
        }
    }
}