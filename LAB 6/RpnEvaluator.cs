namespace LAB_6
{
    public class RpnEvaluator<T> where T : IMyNumber<T>
    {
        private readonly Func<string, T> _parse;

        public RpnEvaluator(Func<string, T> parse)
        {
            _parse = parse ?? throw new ArgumentNullException(nameof(parse));
        }

        public T Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new RpnEvaluationException("Вираз не може бути порожнім.");

            string[] tokens = expression.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            Stack<T> stack = new Stack<T>();

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];
                int position = i + 1;

                if (IsOperator(token))
                {
                    if (stack.Count < 2)
                        throw new InsufficientOperandsException(token, position);

                    T right = stack.Pop();
                    T left = stack.Pop();

                    try
                    {
                        T result = ApplyOperator(left, right, token);
                        stack.Push(result);
                    }
                    catch (DivideByZeroException ex)
                    {
                        throw new RpnEvaluationException($"Ділення на нуль при виконанні оператора '{token}' на позиції {position}.", position, token, ex);
                    }
                    catch (FractionException ex)
                    {
                        throw new RpnEvaluationException($"Помилка арифметики дробів при операторі '{token}' на позиції {position}: {ex.Message}", position, token, ex);
                    }
                }
                else
                {
                    try
                    {
                        T value = _parse(token);
                        stack.Push(value);
                    }
                    catch (Exception ex)
                    {
                        throw new NumberParseException(token, position, ex);
                    }
                }
            }

            if (stack.Count != 1)
                throw new ExtraOperandsException(stack.Count);

            return stack.Pop();
        }

        private bool IsOperator(string token)
        {
            return token is "+" or "-" or "*" or "/";
        }

        private T ApplyOperator(T left, T right, string op)
        {
            return op switch
            {
                "+" => left.Add(right),
                "-" => left.Subtract(right),
                "*" => left.Multiply(right),
                "/" => left.Divide(right),
                _ => throw new RpnEvaluationException($"Невідомий оператор '{op}'.")
            };
        }
    }
}