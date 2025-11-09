using System.Collections;
using Lenyk.AssetsProvider;
using Lenyk.CalculatorRealization.Interfaces;
using UnityEngine.AddressableAssets;

namespace Lenyk.CalculatorRealization.Services
{
    public class AssetProvider : AssetsProviderBase, IWithPreloadAssetProvider
    {
        public void RemoveLoadedAsset(AssetReference reference) =>
            RemoveLoadedAsset(reference.AssetGUID);
        
        public override void Dispose()
        {
            foreach (var handle in _handles.Values)
            foreach (var asyncOperationHandle in handle)
                Addressables.Release(asyncOperationHandle);

            _completedHandles.Clear();
            _handles.Clear();
        }
        
        private void RemoveLoadedAsset(string assetKey)
        {
            RemoveAsset(assetKey, _completedHandles);
            RemoveAsset(assetKey, _handles);;
        }

        private void RemoveAsset(string assetKey, IDictionary handleDictionary)
        {
            if(!handleDictionary.Contains(assetKey))
                return;

            handleDictionary.Remove(assetKey);
        }
    }
}