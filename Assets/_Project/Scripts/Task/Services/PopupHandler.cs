using Cysharp.Threading.Tasks;
using Lenyk.CalculatorRealization.Interfaces;
using Lenyk.CalculatorRealization.Popups.ErrorPopup;
using Lenyk.PopUps.Interfaces;

namespace Lenyk.CalculatorRealization.Services
{
    public class PopupHandler : IPopupHandler
    {
        private readonly IPopupService _popupService;

        public PopupHandler(IPopupService popupService) => 
            _popupService = popupService;

        public async UniTask ShowErrorAsync(string message)
        {
            await UniTask.SwitchToMainThread();
            await _popupService.ShowParametrized<ErrorPopup, ErrorPopupData>(new ErrorPopupData(message));
        }
    }
}