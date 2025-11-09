using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Factories;
using Lenyk.CalculatorRealization.Presentation.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Lenyk.CalculatorRealization.Installers
{
    public class CalculatorInstaller : MonoInstaller<CalculatorInstaller>
    {
        [SerializeField] private AssetReferenceGameObject _historyItemPrefabLink;
        [SerializeField] private AssetReferenceGameObject _calculatorViewAssetLink;
        [SerializeField] private CalculatorViewConfig _calculatorViewConfig;
        [SerializeField] private Transform _calculatorContainer;
        
        public override void InstallBindings()
        {
            var historyItemsPoolContainer = new GameObject("HistoryItemsPoolContainer").transform;
            
            Container.BindInterfacesAndSelfTo<HistoryItemFactory>()
                .AsSingle()
                .WithArguments(_historyItemPrefabLink, historyItemsPoolContainer);
            
            Container.BindInstance(historyItemsPoolContainer)
                .WhenInjectedInto<HistoryItem.Pool>();

            Container.BindMemoryPool<HistoryItem, HistoryItem.Pool>()
                .ExpandByDoubling()
                .FromIFactory(x => 
                    x.To<HistoryItemFactory>().FromResolve())
                .WithArguments(historyItemsPoolContainer);

           Container.BindInterfacesAndSelfTo<CalculatorFactory>()
               .AsSingle()
               .WithArguments(_calculatorViewConfig, _calculatorViewAssetLink, _calculatorContainer);
        }
    }
}