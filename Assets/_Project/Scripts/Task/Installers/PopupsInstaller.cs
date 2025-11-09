using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Popups;
using Lenyk.CalculatorRealization.Services;
using Lenyk.PopUps.Core;
using UnityEngine;
using Zenject;

namespace Lenyk.CalculatorRealization.Installers
{
    public class PopupsInstaller : MonoInstaller<PopupsInstaller>
    {
        [SerializeField] private PopupsLinksConfig  _popupsLinksConfig;
        [SerializeField] private PopupsContainer _popupsContainer;
        [SerializeField] private Bootstrapper _bootstrapper;
        
        public override void InstallBindings()
        {
            var popupsTransform = new GameObject("Popups").transform;
            
            Container.BindInterfacesAndSelfTo<PopupFactory>()
                .AsSingle()
                .WithArguments(_popupsLinksConfig, popupsTransform);
            
            Container.BindInterfacesAndSelfTo<PopupHandler>()
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<PopupsPool>()
                .AsSingle().WithArguments(_popupsContainer, popupsTransform);
            
            Container.BindInterfacesAndSelfTo<PopupService>()
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<Bootstrapper>()
                .FromInstance(_bootstrapper)
                .AsSingle();
        }
    }
}