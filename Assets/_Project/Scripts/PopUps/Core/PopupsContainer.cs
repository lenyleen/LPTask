using System.Collections.Generic;
using Lenyk.PopUps.Interfaces;
using UnityEngine;

namespace Lenyk.PopUps.Core
{
    public class PopupsContainer : MonoBehaviour, IPopupsContainer
    {
        [SerializeField] private Canvas _background;
        
        private readonly HashSet<IPopup> _spawnedPopups = new ();
        
        public void ApplyPopup(IPopup popup)
        {
            _spawnedPopups.Add(popup);
            popup.Initialize(transform);
            _background.enabled = _spawnedPopups.Count > 0;
        }

        public void RemovePopup(IPopup popup)
        {
            _spawnedPopups.Remove(popup);
            _background.enabled = _spawnedPopups.Count > 0;
        }
    }
}