namespace LAB_6
{
    internal static class RpnRunner
    {
        public static void Run()
        {
            Console.WriteLine();
            Console.WriteLine("  ДОДАТКОВЕ ЗАВДАННЯ: ОБЧИСЛЮВАЧ RPN (MyFrac)");
            Console.WriteLine();    
            Console.WriteLine("Приклад виразу: 3/4 1/2 + 2 *");
            Console.Write("Введіть вираз у RPN: ");

            string? expression = Console.ReadLine();
            var evaluator = new RpnEvaluator<MyFrac>(MyFrac.Parse);

            try
            {
                MyFrac result = evaluator.Evaluate(expression!);
                Console.WriteLine($"Результат: {result} (або {result.GetDoubleValue():F4})");
            }
            catch (NumberParseException ex)
            {
                Console.WriteLine($"[Парсинг] {ex.Message} Причина: {ex.InnerException?.Message}");
            }
            catch (InsufficientOperandsException ex)
            {
                Console.WriteLine($"[Стек] {ex.Message}");
            }
            catch (ExtraOperandsException ex)
            {
                Console.WriteLine($"[Стек] {ex.Message}");
            }
            catch (RpnEvaluationException ex)
            {
                Console.WriteLine($"[Помилка RPN] {ex.Message}");
            }

            Console.WriteLine("\nНатисніть Enter, щоб повернутися в меню...");
            Console.ReadLine();
        }
    }
}