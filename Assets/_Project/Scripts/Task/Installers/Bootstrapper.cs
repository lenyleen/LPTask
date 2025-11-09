using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lenyk.CalculatorRealization.Factories;
using Lenyk.CalculatorRealization.Interfaces;
using Lenyk.CalculatorRealization.Presentation.UI;
using UnityEngine;
using Zenject;

namespace Lenyk.CalculatorRealization.Installers
{
    public class Bootstrapper : MonoBehaviour
    {
        private List<IBootstrapInitializable> _bootstrapInitializables = new();
        private List<ISceneInitializable>  _sceneInitializables = new();
        private CalculatorFactory _calculatorFactory;
        private LoadCurtain _loadCurtain;

        [Inject]
        private void Construct(List<IBootstrapInitializable> bootstrapInitializables,
            List<ISceneInitializable> sceneInitializables, CalculatorFactory calculatorFactory,
            LoadCurtain loadCurtain)
        {
            _bootstrapInitializables = bootstrapInitializables;
            _sceneInitializables = sceneInitializables;
            _calculatorFactory = calculatorFactory;
            _loadCurtain = loadCurtain;
        }

        private async void Start()
        {
            await InitializeInitializables(_bootstrapInitializables);
            await InitializeInitializables(_sceneInitializables);

            await _calculatorFactory.Create();

            await _loadCurtain.FadeOutAsync();
        }

        private async UniTask InitializeInitializables<T>(List<T> initializables) where T : IAsyncInitializable
        {
            foreach (var asyncInitializable in initializables)
                await asyncInitializable.InitializeAsync();
        }
    }
}