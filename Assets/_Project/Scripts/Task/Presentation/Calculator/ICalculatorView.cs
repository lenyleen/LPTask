using System;
using Lenyk.CalculatorRealization.Configs;
using Lenyk.CalculatorRealization.Presentation.UI;
using UnityEngine;

namespace Lenyk.CalculatorRealization.Presentation.Calculator
{
    public interface ICalculatorView
    {
        public IObservable<string> OnCalculateClicked { get; }
        public IObservable<string> OnInputChanged { get; }
        IObservable<GameObject> OnItemToDespawn { get; }

        public void Initialize(CalculatorViewConfig config);

        public void ShowResult(HistoryItem historyItem);

        public void ClearInput();
        void SetInput(string input);
    }
}