using System;
using DG.Tweening;
using Lenyk.PopUps.Interfaces;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Lenyk.CalculatorRealization.Popups.ErrorPopup
{
    public class ErrorPopup : MonoBehaviour, IParametrizedPopup<ErrorPopupData>
    {
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private Button _closeButton;
        
        public IObservable<IPopup> OnClose => _onClose;
        
        private readonly ReactiveCommand<IPopup> _onClose = new();
        
        private Tween _showTween;
        private Tween _hideTween;
       
        private void Awake()
        {
            transform.localScale = Vector3.zero;

            _showTween = DOTween.Sequence()
                .Append(transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack))
                .SetAutoKill(false)
                .Pause();

            _hideTween = DOTween.Sequence()
                .Append(transform.DOScale(0.8f, 0.2f).SetEase(Ease.InBack))
                .OnComplete(() => gameObject.SetActive(false))
                .SetAutoKill(false)
                .Pause();

            _closeButton.OnClickAsObservable()
                .Subscribe(_ => Hide())
                .AddTo(this);
        }

        public void Initialize(Transform parent)
        {
            transform.SetParent(parent);
            gameObject.SetActive(false);
        }

        public void SetParams(ErrorPopupData data) =>
            _message.text = data.Message;

        public void Show()
        {
            gameObject.SetActive(true);
            _hideTween.Pause();
            _showTween.Restart();
        }

        public void Hide()
        {
            _showTween.Pause();
            _hideTween.Restart();
            _onClose.Execute(this);
        }

        private void OnDestroy()
        {
            _showTween.Kill();
            _hideTween.Kill();
        }
    }
}