using Cysharp.Threading.Tasks;

namespace Lenyk.PopUps.Interfaces
{
    public interface IPopupService
    {
          public UniTask Show<TPopUp>() where TPopUp : IUnParametrizedPopup;
        
          public UniTask ShowParametrized<TPopUp, TParams>(TParams param)
                    where TPopUp : class, IParametrizedPopup<TParams> where TParams : IPopupParams<TPopUp>;
    }
}