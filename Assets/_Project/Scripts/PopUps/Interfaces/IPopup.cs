using System;
using UnityEngine;

namespace Lenyk.PopUps.Interfaces
{
    public interface IPopup
    {
        public void Show();
        public void Initialize(Transform parent);
        public IObservable<IPopup> OnClose { get; }
    }

    public interface IUnParametrizedPopup : IPopup
    { }
    
    public interface IParametrizedPopup<in TParams> : IPopup
    {
        public void SetParams(TParams data);
    }
}