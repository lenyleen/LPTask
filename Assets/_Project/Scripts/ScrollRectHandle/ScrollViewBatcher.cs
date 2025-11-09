using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lenyk.ScrollRectHandle
{
    public class ScrollViewBatcher
    {
        private readonly RectTransform _content;
        private readonly List<RectTransform> _batch = new(16);
        private bool _flushScheduled;

        public int BatchCount => _batch.Count;
        public bool IsFlushScheduled => _flushScheduled;

        public ScrollViewBatcher(RectTransform content)
        {
            _content = content;
        }

        public bool TryAddItem(RectTransform pooledItem)
        {
            if (pooledItem == null || pooledItem.transform is not RectTransform rt)
                return false;

            if (pooledItem.gameObject.activeSelf)
                pooledItem.gameObject.SetActive(false);

            if (!rt.IsChildOf(_content))
                rt.SetParent(_content, false);

            rt.SetSiblingIndex(0);

            _batch.Add(pooledItem);

            return true;
        }

        public void ScheduleFlush(Action flushAction)
        {
            _flushScheduled = true;
            flushAction?.Invoke();
        }

        public void ActivateAndClear()
        {
            foreach (var item in _batch)
            {
                if (item != null && !item.gameObject.activeSelf)
                    item.gameObject.SetActive(true);
            }
            _batch.Clear();
        }

        public void ClearFlushFlag() => 
            _flushScheduled = false;
    }
}