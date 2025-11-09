using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Lenyk.ScrollRectHandle
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LayoutElement)), RequireComponent(typeof(ScrollRect))]
    public sealed class ResizableScrollRect : MonoBehaviour
    {
        [Header("Hierarchy")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private LayoutElement _scrollLayoutElement;

        [Header("Bounds")]
        [SerializeField] private float _minHeight = 0f;
        [SerializeField] private float _maxHeight = 600f;

        [Header("Tuning")]
        [SerializeField] private float _eps = 0.5f;
        [SerializeField] private int _firstShowStabilizePasses = 2;
        
        [Header("FX")]
        [SerializeField] private CanvasGroup _canvasGroup;

        private ScrollViewBatcher _batcher;
        private ScrollViewResizer _resizer;
        private ScrollViewVisibility _visibility;
        private int _maxItemsVisible;
        private Queue<RectTransform> _items;

        private void Awake()
        {
            _batcher = new ScrollViewBatcher(_content);
            _resizer = new ScrollViewResizer(_content, _scrollLayoutElement, _minHeight, _maxHeight, _eps);
            _visibility = new ScrollViewVisibility(_canvasGroup);
        }

        public void Initialize(int maxItemsVisible)
        {
            _maxItemsVisible = maxItemsVisible;
            _items = new Queue<RectTransform>(_maxItemsVisible);
        }
        
        public ItemAddResult TryAddItem(RectTransform pooledItem, out RectTransform itemToDespawn)
        {
            itemToDespawn = null;
            var addResult = ItemAddResult.Added;

            if (_items.Count >= _maxItemsVisible)
            {
                itemToDespawn = _items.Dequeue();
                addResult = ItemAddResult.Replaced;
            }

            if (!_batcher.TryAddItem(pooledItem))
            {
                itemToDespawn = pooledItem;
                return ItemAddResult.Failed;
            }

            _items.Enqueue(pooledItem);
            
            if (!_batcher.IsFlushScheduled)
                _batcher.ScheduleFlush(() => FlushAsync(this.GetCancellationTokenOnDestroy()).Forget());

            return addResult;
        }

        private async UniTask FlushAsync(CancellationToken ct)
        {
            try
            {
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, ct);

                if (_batcher.BatchCount == 0)
                    return;

                _visibility.HideOnFirstShow();
                _batcher.ActivateAndClear();

                var passes = _visibility.IsFirstShow ? Mathf.Max(1, _firstShowStabilizePasses) : 1;
                await _resizer.ResizeAsync(ct, passes);
            
                _visibility.RevealAfterFirstShow();
            }
            catch (OperationCanceledException) { /* ignored */ }
            finally
            {
                _batcher.ClearFlushFlag();
            }
        }

        private void OnDestroy()
        {
            _items?.Clear();
            _batcher.ClearFlushFlag();
        }
    }
}