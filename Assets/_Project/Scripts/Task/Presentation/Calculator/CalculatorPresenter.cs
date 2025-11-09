using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lenyk.Calculator;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Data;
using Lenyk.CalculatorRealization.Interfaces;
using Lenyk.CalculatorRealization.Presentation.UI;
using Lenyk.DataLoader;
using UniRx;
using UnityEngine;

namespace Lenyk.CalculatorRealization.Presentation.Calculator
{
    public class CalculatorPresenter : IDisposable
    {
        private readonly ICalculatorView _view;
        private readonly ICalculator _calculator;
        private readonly ILoadedDataProvider<CalculationData> _historyProvider;
        private readonly IPopupHandler _popupHandler;
        private readonly HistoryItem.Pool _historyItemPool;
        private readonly CalculatorViewConfig _config;
        private readonly CompositeDisposable _disposable = new();
        private readonly CancellationTokenSource _cts = new();

        private CalculationData _calculationData;

        public CalculatorPresenter(ICalculatorView view, ICalculator calculator, 
            ILoadedDataProvider<CalculationData> historyProvider, IPopupHandler popupHandler,
            HistoryItem.Pool historyItemPool, CalculatorViewConfig config)
        {
            _view = view;
            _calculator = calculator;
            _historyProvider = historyProvider;
            _popupHandler = popupHandler;
            _historyItemPool = historyItemPool;
            _config = config;
        }

        public async UniTask InitializeAsync()
        {
            _calculationData = await _historyProvider.LoadData().AttachExternalCancellation(_cts.Token);
            
            _view.Initialize(_config);

            var maxItemsToShow = Math.Min(_calculationData.History.Count, _config.MaxHistoryItemsCount);
            var startIndex = _calculationData.History.Count - maxItemsToShow;
            
            for (int j = startIndex; j < _calculationData.History.Count; j++)
            {
                var historyItem = _historyItemPool.Spawn(_calculationData.History[j]);
                _view.ShowResult(historyItem);
            }
            
            _view.SetInput(_calculationData.LastInput);
            
            _view.OnCalculateClicked.Subscribe(OnCalculateClicked).AddTo(_disposable);
            _view.OnInputChanged.Subscribe(OnInputChanged).AddTo(_disposable);
            _view.OnItemToDespawn.Subscribe(DespawnItem).AddTo(_disposable);
        }

        public void Dispose()
        {
            _cts.Cancel();
            _disposable.Dispose();
            _cts.Dispose();
        }
        
        private void OnInputChanged(string input)
        {
            _calculationData.UpdateLastInput(input);
            SaveHistoryAsync().Forget();
        }

        private void OnCalculateClicked(string equation) => 
            HandleSingleCalculateAsync(equation).Forget();
        
        private void DespawnItem(GameObject historyItemToDespawn)
        {
            if(historyItemToDespawn.TryGetComponent<HistoryItem>(out var historyItemComponent))
                _historyItemPool.Despawn(historyItemComponent);
        }

        private async UniTask HandleSingleCalculateAsync(string equation)
        {
            try
            {
                var result = _calculator.Calculate(equation);

                if (!result.IsSuccess) 
                    await _popupHandler.ShowErrorAsync("Please check the expression you just entered");
                else
                    _view.ClearInput();
                
                if(!_calculationData.TryAddToHistory(result.FormattedResult))
                    await _popupHandler.ShowErrorAsync("Unexpected result");
                
                await SaveHistoryAsync();
                
                await UniTask.SwitchToMainThread();
                var historyItem = _historyItemPool.Spawn(result.FormattedResult);
                _view.ShowResult(historyItem);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                await _popupHandler.ShowErrorAsync("Unexpected error during calculation");
                Debug.LogException(ex);
            }
        }
        
        private async UniTask SaveHistoryAsync()
        {
            if (_calculationData == null) return;

            try
            {
                await _historyProvider.SaveData(_calculationData).AttachExternalCancellation(_cts.Token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                await _popupHandler.ShowErrorAsync("Failed to save history");
                Debug.LogException(ex);
            }
        }
    }
}