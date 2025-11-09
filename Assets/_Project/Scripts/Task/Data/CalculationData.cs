using System.Collections.Generic;
using Lenyk.DataLoader;
using Newtonsoft.Json;

namespace Lenyk.CalculatorRealization.Data
{
    public class CalculationData : ILoadedData
    {
        [JsonProperty]public string LastInput { get; private set; }
        [JsonIgnore] public IReadOnlyList<string> History => _history;
        
        [JsonProperty] private List<string> _history;
        
        public CalculationData(string lastInput, List<string> history)
        {
            LastInput = lastInput;
            _history = history;
        }

        public bool TryAddToHistory(string input)
        {
            if (input == null)
                return false;
            
            _history.Add(input);
            return true;
        }
        
        public void UpdateLastInput(string input)
         =>  LastInput = input;
    }
}