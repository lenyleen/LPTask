using System;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Presentation.UI;
using Lenyk.ScrollRectHandle;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Lenyk.CalculatorRealization.Presentation.Calculator
{
    public class CalculatorView : MonoBehaviour, ICalculatorView
    {
        [SerializeField] private ResizableScrollRect _history;
        [SerializeField] private TMP_InputField  _inputField;
        [SerializeField] private Button _claculateButton;

        public IObservable<string> OnCalculateClicked => _calculateCommand;
        public IObservable<string> OnInputChanged => _inputChanged;
        public IObservable<GameObject> OnItemToDespawn => _itemToDespawn;
        
        private readonly ReactiveCommand<string> _calculateCommand = new();
        private readonly ReactiveCommand<string> _inputChanged = new();
        private readonly ReactiveCommand<GameObject> _itemToDespawn = new();
        
        public void Initialize(CalculatorViewConfig config)
        {
            _inputField.onValueChanged
                .AsObservable()
                .ThrottleFirst(TimeSpan.FromMilliseconds(config.TextInputDebounce))
                .DistinctUntilChanged()
                .Subscribe(val => 
                    _inputChanged.Execute(val))
                .AddTo(this);

            _claculateButton
                .OnClickAsObservable()
                .Subscribe(_ => 
                    _calculateCommand.Execute(_inputField.text))
                .AddTo(this);
            
            _history.Initialize(config.MaxHistoryItemsCount);
        }

        public void ShowResult(HistoryItem historyItem)
        { 
            if(_history.TryAddItem(historyItem.RectTransform, out var item) is ItemAddResult.Added)
                return;
            
            _itemToDespawn.Execute(item.gameObject);
        }

        private void OnApplicationQuit() => 
            _inputChanged.Execute(_inputField.text);

        public void SetInput(string input) => 
            _inputField.text = input;

        public void ClearInput() => 
            _inputField.text = "";
    }
}