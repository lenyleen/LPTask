using UnityEngine;

namespace Lenyk.ScrollRectHandle
{
    public class ScrollViewVisibility
    {
        private readonly CanvasGroup _canvasGroup;

        public bool IsFirstShow { get; private set; } = true;

        public ScrollViewVisibility(CanvasGroup canvasGroup) => 
            _canvasGroup = canvasGroup;

        public void HideOnFirstShow()
        {
            if (IsFirstShow && _canvasGroup != null)
                _canvasGroup.alpha = 0f;
        }

        public void RevealAfterFirstShow()
        {
            if (IsFirstShow && _canvasGroup != null)
                _canvasGroup.alpha = 1f;

            IsFirstShow = false;
        }
    }
}