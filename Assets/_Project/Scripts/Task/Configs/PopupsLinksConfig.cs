using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Lenyk.CalculatorRealization.Configs
{
    [CreateAssetMenu(menuName = "Configs/PopupsLinksConfig")]
    public class PopupsLinksConfig : ScriptableObject
    {
        [field: SerializeField] public List<AssetReferenceGameObject> PopupsLinks { get; private set; }
    }
}