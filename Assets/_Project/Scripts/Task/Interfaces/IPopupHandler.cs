using Cysharp.Threading.Tasks;

namespace Lenyk.CalculatorRealization.Interfaces
{
    public interface IPopupHandler
    {
        public UniTask ShowErrorAsync(string message);
    }
}