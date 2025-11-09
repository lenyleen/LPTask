using System;
using Cysharp.Threading.Tasks;
using Lenyk.AssetsProvider;
using Lenyk.CalculatorRealization.Interfaces;
using Lenyk.CalculatorRealization.Presentation.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Lenyk.CalculatorRealization.Factories
{
    public class HistoryItemFactory : IFactory<HistoryItem>, IBootstrapInitializable
    {
        private readonly IAssetsProvider _assetsProvider;
        private readonly AssetReferenceGameObject _prefabReference;
        private readonly IInstantiator _instantiator;
        private readonly Transform _parentTransform;
        
        private HistoryItem _prefab;

        public HistoryItemFactory(IAssetsProvider assetsProvider, AssetReferenceGameObject prefabReference, 
            IInstantiator instantiator, Transform parentTransform)
        {
            _assetsProvider = assetsProvider;
            _prefabReference = prefabReference;
            _instantiator = instantiator;
            _parentTransform = parentTransform;
        }

        public async UniTask InitializeAsync()
        {
            var prefabLoadResult = (await _assetsProvider.Load<GameObject>(_prefabReference))
                .TryGetComponent(out _prefab);
            
            if(!prefabLoadResult)
                throw new Exception("[HistoryItemFactory] Failed to load HistoryItem prefab from Addressables" +
                                    ", check the link.");
        }

        public HistoryItem Create() => 
            _instantiator.InstantiatePrefabForComponent<HistoryItem>(_prefab, _parentTransform);
    }
}