namespace LAB_6
{
    public class RpnEvaluationException : Exception
    {
        public int TokenIndex { get; }
        public string Token { get; }

        public RpnEvaluationException(string message, int tokenIndex = -1, string token = "", Exception? innerException = null)
            : base(message, innerException)
        {
            TokenIndex = tokenIndex;
            Token = token;
        }
    }

    public class InsufficientOperandsException : RpnEvaluationException
    {
        public InsufficientOperandsException(string op, int tokenIndex)
            : base($"Нестача операндів у стеку для оператора '{op}' на позиції {tokenIndex}.", tokenIndex, op) { }
    }

    public class ExtraOperandsException : RpnEvaluationException
    {
        public int RemainingCount { get; }

        public ExtraOperandsException(int remainingCount)
            : base($"Помилка виразу: після обчислення у стеку залишилося зайвих операндів: {remainingCount}.")
        {
            RemainingCount = remainingCount;
        }
    }

    public class NumberParseException : RpnEvaluationException
    {
        public NumberParseException(string token, int tokenIndex, Exception innerException)
            : base($"Помилка парсингу числа '{token}' на позиції {tokenIndex}.", tokenIndex, token, innerException) { }
    }
}