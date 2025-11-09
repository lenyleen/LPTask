using Lenyk.AssetsProvider;
using UnityEngine.AddressableAssets;

namespace Lenyk.CalculatorRealization.Interfaces
{
    public interface IWithPreloadAssetProvider : IAssetsProvider
    {
        public void RemoveLoadedAsset(AssetReference reference);
    }
}