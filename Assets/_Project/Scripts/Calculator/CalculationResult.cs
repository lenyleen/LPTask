namespace Lenyk.Calculator
{
    public class CalculationResult
    {
        public bool IsSuccess { get; }
        public string FormattedResult { get; }
        public long Result { get; }

        private CalculationResult(bool isSuccess, string formattedResult,  long result)
        {
            IsSuccess = isSuccess;
            FormattedResult = formattedResult;
            Result = result;
        }

        public static CalculationResult Success(string equation, long sum)
        {
            var formatted = $"{equation} = {sum}";
            return new CalculationResult(true, formatted, sum);
        }

        public static CalculationResult Failure(string equation)
        {
            var formatted = $"{equation} = Error";
            return new CalculationResult(false,  formatted, 0);
        }
    }
}