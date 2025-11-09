using Cysharp.Threading.Tasks;

namespace Lenyk.PopUps.Interfaces
{
    public interface IPopupFactory
    {
        public UniTask<T> CreatePopUp<T>() where T : IPopup;
    }
}