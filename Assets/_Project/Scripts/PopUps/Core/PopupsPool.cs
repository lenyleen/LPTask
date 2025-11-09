using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lenyk.PopUps.Interfaces;
using UnityEngine;

namespace Lenyk.PopUps.Core
{
    public sealed class PopupsPool : IPopupsPool
    {
        private readonly Dictionary<Type, Stack<IPopup>> _pooledPools = new();
        private readonly IPopupFactory _popupFactory;
        private readonly Transform _popupsPoolTransform;
        private readonly IPopupsContainer _popupsContainer;

        public PopupsPool(IPopupFactory popupFactory, Transform parent, IPopupsContainer popupsContainer)
        {
            _popupFactory = popupFactory;
            _popupsPoolTransform = parent;
            _popupsContainer = popupsContainer;
        }

        public async UniTask<TPopUp> Spawn<TPopUp>() where TPopUp : IPopup
        {
            if(!_pooledPools.TryGetValue(typeof(TPopUp), out var pool))
                _pooledPools.Add(typeof(TPopUp), pool = new Stack<IPopup>());

            var popup = pool.Count > 0 
                ? pool.Pop() 
                : await _popupFactory.CreatePopUp<TPopUp>();
            
            _popupsContainer.ApplyPopup(popup);
            
            return (TPopUp)popup;
        }

        public void DespawnPopup(IPopup popup)
        {
            if(!_pooledPools.TryGetValue(popup.GetType(), out var pool))
                throw new Exception($"No pool found for {popup.GetType().Name}");
            
            popup.Initialize(_popupsPoolTransform);
            _popupsContainer.RemovePopup(popup);
            pool.Push(popup);
        }
    }
}