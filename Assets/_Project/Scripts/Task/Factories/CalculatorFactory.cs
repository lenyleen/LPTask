using System;
using Cysharp.Threading.Tasks;
using Lenyk.AssetsProvider;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Interfaces;
using Lenyk.CalculatorRealization.Presentation.Calculator;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Lenyk.CalculatorRealization.Factories
{
    public class CalculatorFactory : ISceneInitializable
    {
        private readonly Transform _calculatorContainer;
        private readonly IInstantiator _instantiator;
        private readonly AssetReferenceGameObject _viewAssetLink;
        private readonly IAssetsProvider _assetsProvider;
        private readonly CalculatorViewConfig _config;
        
        private CalculatorView _calculatorViewPrefab;

        public CalculatorFactory(Transform calculatorContainer, IInstantiator instantiator, 
            AssetReferenceGameObject viewAssetLink, IAssetsProvider assetsProvider, CalculatorViewConfig config)
        {
            _calculatorContainer = calculatorContainer;
            _instantiator = instantiator;
            _viewAssetLink = viewAssetLink;
            _assetsProvider = assetsProvider;
            _config = config;
        }

        public async UniTask InitializeAsync()
        {
            var prefabLoadResult = (await _assetsProvider.Load<GameObject>(_viewAssetLink))
                .TryGetComponent(out  _calculatorViewPrefab);
            
            if(!prefabLoadResult)
                throw new Exception("[CalculatorFactory] Failed to load CalculatorView prefab from Addressables" +
                                    ", check the link.");
        }

        public async UniTask Create()
        {
            var view = _instantiator.InstantiatePrefabForComponent<CalculatorView>(_calculatorViewPrefab, _calculatorContainer);
            
            var presenter = _instantiator.Instantiate<CalculatorPresenter>(new object[]{_config, view});
            
            await presenter.InitializeAsync();
        }
    }
}