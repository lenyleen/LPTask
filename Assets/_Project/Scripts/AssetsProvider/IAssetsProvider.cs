using System;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace Lenyk.AssetsProvider
{
    public interface IAssetsProvider : IDisposable
    {
        public UniTask<T> Load<T>(AssetReference reference) where T : class;
        public UniTask<T> Load<T>(string assetKey) where T : class;
    }
}