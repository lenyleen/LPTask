using Lenyk.PopUps.Interfaces;

namespace Lenyk.CalculatorRealization.Popups.ErrorPopup
{
    public struct ErrorPopupData : IPopupParams<ErrorPopup>
    {
        public string Message { get;}

        public ErrorPopupData(string message) => 
            Message = message;
    }
}