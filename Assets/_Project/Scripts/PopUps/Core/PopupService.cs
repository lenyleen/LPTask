using Cysharp.Threading.Tasks;
using Lenyk.PopUps.Interfaces;
using UniRx;

namespace Lenyk.PopUps.Core
{
    public sealed class PopupService : IPopupService
    {
        private readonly IPopupsPool _popupsPool;

        public PopupService(IPopupsPool popupsPool)
        {
            _popupsPool = popupsPool;
        }
        
        public async UniTask Show<TPopUp>() where TPopUp : IUnParametrizedPopup
        {
            var popUp = await SpawnPopUp<TPopUp>();

            popUp.Show();
        }

        public async UniTask ShowParametrized<TPopUp, TParams>(TParams param)
            where TPopUp : class, IParametrizedPopup<TParams> where TParams : IPopupParams<TPopUp>
        {
            var popUp = await SpawnPopUp<TPopUp>();

            popUp.SetParams(param);
            
            popUp.Show();
        }

        private async UniTask<TPopUp> SpawnPopUp<TPopUp>() where TPopUp : IPopup
        {
            var popUp = await _popupsPool.Spawn<TPopUp>();

            popUp.OnClose.Take(1)
                .Subscribe(Despawn);
            
            return popUp;
        }

        private void Despawn(IPopup popUp) => 
            _popupsPool.DespawnPopup(popUp);
    }
}