using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Interfaces;
using Lenyk.PopUps.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Lenyk.CalculatorRealization.Popups
{
    public class PopupFactory : IPopupFactory, IBootstrapInitializable
    {
        private readonly IWithPreloadAssetProvider _assetsProvider;
        private readonly PopupsLinksConfig  _config;
        private readonly Transform _popupsContainer;
        private readonly IInstantiator  _instantiator;
        
        private Dictionary<Type, AssetReferenceGameObject> _popUpPrefabs = new ();

        public PopupFactory(IWithPreloadAssetProvider assetsProvider, PopupsLinksConfig config, 
            Transform popupsContainer, IInstantiator instantiator)
        {
            _assetsProvider = assetsProvider;
            _config = config;
            _popupsContainer = popupsContainer;
            _instantiator = instantiator;
        }

        public async UniTask InitializeAsync()
        {
            foreach (var reference in _config.PopupsLinks)
            {
                var prefab = await _assetsProvider.Load<GameObject>(reference);
                var componentGetResul = prefab.TryGetComponent<IPopup>(out var component);

                if(!componentGetResul)
                {
                    Debug.LogWarning("PopUp prefab does not implement IPopUp interface: " + prefab.name);
                    continue;
                }

                _popUpPrefabs.TryAdd(component.GetType(),reference);

                _assetsProvider.RemoveLoadedAsset(reference);
            }
        }
        
        public async UniTask<T> CreatePopUp<T>() where T : IPopup
        {
            var type = typeof(T);
            if (!_popUpPrefabs.TryGetValue(type, out var reference))
                throw new Exception($"No prefab found for {type.Name}");

            var prefab = await _assetsProvider.Load<GameObject>(reference);

            var instance = _instantiator.InstantiatePrefabForComponent<T>(prefab,_popupsContainer);
            return instance;
        }
    }
}