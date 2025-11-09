using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Data;
using Lenyk.DataLoader;

namespace Lenyk.CalculatorRealization.Services
{
    public class HistoryProvider : ILoadedDataProvider<CalculationData>, IDisposable
    {
        private readonly ISaveService _saveService;
        private readonly string _calculationsSaveKey;
        private readonly SemaphoreSlim _saveLock = new SemaphoreSlim(1, 1);
        private bool _disposed;

        public HistoryProvider(ISaveService saveService, SaveKeys saveKeys)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            _calculationsSaveKey = saveKeys?.CalculationsSaveKey ?? throw new ArgumentNullException(nameof(saveKeys));
        }

        public async UniTask<CalculationData> LoadData(CancellationToken cancellationToken = default)
        {
            var result = await _saveService.TryLoadData<CalculationData>(_calculationsSaveKey)
                                        .AttachExternalCancellation(cancellationToken);

            return !result.Success ? new CalculationData(string.Empty, new List<string>()) : result.Data.LoadedData;
        }
        
        public async UniTask SaveData(CalculationData dataToSave, CancellationToken cancellationToken = default)
        {
            if (dataToSave == null) 
                throw new ArgumentNullException(nameof(dataToSave));
            
            ThrowIfDisposed();
            
            await _saveLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await _saveService
                    .SaveData(dataToSave, _calculationsSaveKey)
                    .AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                _saveLock.Release();
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) 
                throw new ObjectDisposedException(nameof(HistoryProvider));
        }

        public void Dispose()
        {
            if (_disposed) return;
            _saveLock.Dispose();
            _disposed = true;
        }
    }  
}
