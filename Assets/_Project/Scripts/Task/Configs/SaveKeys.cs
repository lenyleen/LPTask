using UnityEngine;

namespace Lenyk.CalculatorRealization.Configs
{
    [CreateAssetMenu(menuName = "Configs/SaveKeys")]
    public class SaveKeys : ScriptableObject
    {
        [field: SerializeField] public string CalculationsSaveKey { get; private set; }
    }
}