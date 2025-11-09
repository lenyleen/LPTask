namespace Lenyk.PopUps.Interfaces
{
    public interface IPopupsContainer
    {
        public void ApplyPopup(IPopup popup);
        public void RemovePopup(IPopup popup);
    }
}