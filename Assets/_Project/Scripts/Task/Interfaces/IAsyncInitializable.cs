using Cysharp.Threading.Tasks;

namespace Lenyk.CalculatorRealization.Interfaces
{
    public interface IAsyncInitializable
    {
        public UniTask InitializeAsync();
    }

    public interface IBootstrapInitializable : IAsyncInitializable
    {
    }

    public interface ISceneInitializable : IAsyncInitializable
    {
    }
}