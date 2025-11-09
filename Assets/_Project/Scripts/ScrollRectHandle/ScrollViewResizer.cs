using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Lenyk.ScrollRectHandle
{
    public class ScrollViewResizer
    {
        private readonly RectTransform _content;
        private readonly LayoutElement _scrollLayoutElement;
        private readonly float _minHeight;
        private readonly float _maxHeight;
        private readonly float _eps;

        public ScrollViewResizer(RectTransform content, LayoutElement layoutElement, 
            float minHeight, float maxHeight, float eps)
        {
            _content = content;
            _scrollLayoutElement = layoutElement;
            _minHeight = minHeight;
            _maxHeight = maxHeight;
            _eps = eps;
        }

        public async UniTask ResizeAsync(System.Threading.CancellationToken ct, int passes)
        {
            for (var i = 0; i < passes; i++)
            {
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, ct);

                var targetHeight = CalculateTargetHeight();

                if (ApplyHeight(targetHeight))
                    Canvas.ForceUpdateCanvases();
            }
        }

        private float CalculateTargetHeight()
        {
            if (_content != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_content);

            Canvas.ForceUpdateCanvases();

            var preferred = _content != null ? LayoutUtility.GetPreferredHeight(_content) : 0f;

            if (preferred <= 0.01f)
                preferred = 0f;

            return Mathf.Clamp(preferred, _minHeight, _maxHeight);
        }

        private bool ApplyHeight(float targetHeight)
        {
            return _scrollLayoutElement != null && ApplyHeightToLayoutElement(targetHeight);
        }

        private bool ApplyHeightToLayoutElement(float targetHeight)
        {
            if (Mathf.Abs(_scrollLayoutElement.preferredHeight - targetHeight) <= _eps)
                return false;

            _scrollLayoutElement.preferredHeight = targetHeight;
            _scrollLayoutElement.flexibleHeight = 0f;
            return true;
        }
    }
}