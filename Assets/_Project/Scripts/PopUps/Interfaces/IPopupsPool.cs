using Cysharp.Threading.Tasks;

namespace Lenyk.PopUps.Interfaces
{
    public interface IPopupsPool
    {
        public UniTask<TPopUp> Spawn<TPopUp>() where TPopUp : IPopup;
        public void DespawnPopup(IPopup popup);
    }
}