using UnityEngine;

namespace Lenyk.CalculatorRealization.Configs
{
    [CreateAssetMenu(menuName = "Configs/CalculatorViewConfig")]
    public class CalculatorViewConfig : ScriptableObject
    {
        [field: SerializeField] public int TextInputDebounce { get; private set; } = 300;
        [field: SerializeField] public int MaxHistoryItemsCount { get; private set; } = 10;
    }
}