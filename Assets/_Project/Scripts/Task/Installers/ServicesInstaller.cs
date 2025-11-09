using Lenyk.Calculator;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Presentation.UI;
using Lenyk.CalculatorRealization.Services;
using UnityEngine;
using Zenject;

namespace Lenyk.CalculatorRealization.Installers
{
    public class ServicesInstaller : MonoInstaller<ServicesInstaller>
    {
        [SerializeField] private SaveKeys _saveKeys;
        [SerializeField] private LoadCurtain _loadCurtain;
        
        public override void InstallBindings()
        {
            Container.BindInstance(_loadCurtain)
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<SumCalculator>()
                .AsSingle();

            Container.BindInterfacesAndSelfTo<LocalSaveService>()
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<Services.AssetProvider>()
                .AsSingle();

            Container.BindInterfacesAndSelfTo<HistoryProvider>()
                .AsSingle()
                .WithArguments(_saveKeys);
        }
    }
}