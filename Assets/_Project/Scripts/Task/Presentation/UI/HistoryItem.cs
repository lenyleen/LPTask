using TMPro;
using UnityEngine;
using Zenject;

namespace Lenyk.CalculatorRealization.Presentation.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class HistoryItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _message;

        public RectTransform RectTransform {get; private set;}
        
        private void Awake() => 
            RectTransform = GetComponent<RectTransform>();

        private void Initialize(string message) => 
            _message.text = message;

        public class Pool : MonoMemoryPool<string,HistoryItem>
        {
            private Transform _parent;

            [Inject]
            private void Construct(Transform parent) => 
                _parent = parent;
            
            protected override void Reinitialize(string message, HistoryItem item) => 
                item.Initialize(message);

            protected override void OnDespawned(HistoryItem item)
            {
                base.OnDespawned(item);
                item.transform.SetParent(_parent);
                item.gameObject.SetActive(false);
            }
        }
    }
}