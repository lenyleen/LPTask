using System;
using System.Runtime.CompilerServices;

namespace Lenyk.Calculator
{
    public sealed class SumCalculator : ICalculator
    {
        private const long MaxDiv10     = long.MaxValue / 10;          // 922337203685477580
        private const int  MaxLastDigit = (int)(long.MaxValue % 10);   // 7

        public CalculationResult Calculate(string equation) =>
            equation == null ? 
                CalculationResult.Failure("NaN") : Sum(equation);

        private CalculationResult Sum(string equation)
        {
            long sum = 0;
            if (equation.Length == 0)
                return CalculationResult.Failure("N/A");

            long current = 0;
            var expectNumber = true;
            var numbersCount = 0;

            for (var i = 0; i < equation.Length; i++)
            {
                var ch = equation[i];

                switch (ch)
                {
                    case >= '0' and <= '9':
                    {
                        var digit = ch - '0';
                        if (!TryAppendDigit(ref current, digit))
                            return CalculationResult.Failure(equation);

                        expectNumber = false;
                        break;
                    }
                    case '+':
                    {
                        if (expectNumber || !TryAccumulate(ref sum, current))
                            return CalculationResult.Failure(equation);

                        numbersCount++;
                        current = 0;
                        expectNumber = true;
                        break;
                    }
                    default:
                        return CalculationResult.Failure(equation);
                }
            }
            
            if (expectNumber || !TryAccumulate(ref sum, current))
                return CalculationResult.Failure(equation);

            numbersCount++;

            return numbersCount < 2 ? CalculationResult.Failure(equation) : CalculationResult.Success(equation, sum);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryAppendDigit(ref long value, int digit)
        {
            if (value > MaxDiv10 || (value == MaxDiv10 && digit > MaxLastDigit))
                return false;

            value = value * 10 + digit;
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryAccumulate(ref long sum, long add)
        {
            if (sum > long.MaxValue - add) return false;
            sum += add;
            return true;
        }
    }
}