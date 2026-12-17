namespace LAB_6
{
    internal static class FractionsTests
    {
        public static void Run()
        {
            bool backToBlock2 = false;

            while (!backToBlock2)
            {
                Console.WriteLine("ПІДБЛОК 2.1: ТЕСТУВАННЯ КЛАСУ MyFrac");
                Console.WriteLine();
                Console.WriteLine("1. Створити дріб та вивести його значення");
                Console.WriteLine("2. Додавання двох дробів (+)");
                Console.WriteLine("3. Віднімання двох дробів (-)");
                Console.WriteLine("4. Множення двох дробів (*)");
                Console.WriteLine("5. Ділення двох дробів (/)");
                Console.WriteLine("6. Обчислити суму CalcSum1(n)");
                Console.WriteLine("7. Обчислити добуток CalcSum2(n)");
                Console.WriteLine("8. Тест виділення цілої частини (ToStringWithIntegerPart)");
                Console.WriteLine("9. Демонстрація незмінності об'єктів (Immutability)");
                Console.WriteLine("0. Повернутися назад");
                Console.WriteLine();
                Console.Write("Оберіть дію (0-9): ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": TestCreateFraction(); break;
                    case "2": TestAdd(); break;
                    case "3": TestSubtract(); break;
                    case "4": TestMultiply(); break;
                    case "5": TestDivide(); break;
                    case "6": TestCalcSum1(); break;
                    case "7": TestCalcSum2(); break;
                    case "8": TestIntegerPart(); break;
                    case "9": TestImmutability(); break;
                    case "0": backToBlock2 = true; break;
                    default: Console.WriteLine("Невірний вибір! Введіть число від 0 до 9."); break;
                }
            }
        }

        private static void TestCreateFraction()
        {
            Console.WriteLine("[ 1. Створення дробу ]");
            MyFrac f = ReadFractionFromConsole("Введіть дріб:");
            Console.WriteLine($"Рядковий вигляд (ToString): {f}");
            Console.WriteLine($"Дійсне значення (GetDoubleValue): {f.GetDoubleValue():F4}");
            Console.WriteLine($"З виділеною цілою частиною: {f.ToStringWithIntegerPart()}");
        }

        private static void TestAdd()
        {
            Console.WriteLine("[ 2. Додавання дробів ]");
            MyFrac f1 = ReadFractionFromConsole("Перший дріб:");
            MyFrac f2 = ReadFractionFromConsole("Другий дріб:");
            Console.WriteLine($"Результат: {f1} + {f2} = {f1 + f2}");
        }

        private static void TestSubtract()
        {
            Console.WriteLine("[ 3. Віднімання дробів ]");
            MyFrac f1 = ReadFractionFromConsole("Перший дріб:");
            MyFrac f2 = ReadFractionFromConsole("Другий дріб:");
            Console.WriteLine($"Результат: {f1} - {f2} = {f1 - f2}");
        }

        private static void TestMultiply()
        {
            Console.WriteLine("[ 4. Множення дробів ]");
            MyFrac f1 = ReadFractionFromConsole("Перший дріб:");
            MyFrac f2 = ReadFractionFromConsole("Другий дріб:");
            Console.WriteLine($"Результат: {f1} * {f2} = {f1 * f2}");
        }

        private static void TestDivide()
        {
            Console.WriteLine("[ 5. Ділення дробів ]");
            MyFrac f1 = ReadFractionFromConsole("Перший дріб:");
            while (true)
            {
                try
                {
                    MyFrac f2 = ReadFractionFromConsole("Другий дріб:");
                    MyFrac result = f1 / f2;
                    Console.WriteLine($"Результат: {f1} / {f2} = {result}");
                    break;
                }
                catch (ZeroDenominatorException ex)
                {
                    Console.WriteLine($"Помилка ділення: {ex.Message} Введіть інший дільник (не нуль).");
                }
            }
        }

        private static void TestCalcSum1()
        {
            Console.WriteLine("[ 6. Обчислення CalcSum1(n) = 1/(1*2) + 1/(2*3) + ... + 1/(n*(n+1)) ]");
            Console.Write("Введіть n (кількість елементів): ");
            if (int.TryParse(Console.ReadLine(), out int n))
            {
                try
                {
                    MyFrac sum = MyFrac.CalcSum1(n);
                    Console.WriteLine($"Обчислено суму для n={n}: {sum}");
                }
                catch (InvalidSeriesLimitException ex)
                {
                    int fixedN = Math.Max(ex.SuggestedValue, Math.Abs(ex.InvalidValue));
                    Console.WriteLine($"Попередження: {ex.Message}");
                    Console.WriteLine($"Автоматичне виправлення: замінюємо n = {ex.InvalidValue} на n = {fixedN}.");
                    MyFrac sum = MyFrac.CalcSum1(fixedN);
                    Console.WriteLine($"Обчислено суму для n={fixedN}: {sum}");
                }
            }
            else
            {
                Console.WriteLine("Некоректне ціле число!");
            }
        }

        private static void TestCalcSum2()
        {
            Console.WriteLine("[ 7. Обчислення CalcSum2(n) = (1-1/4)*(1-1/9)*...*(1-1/n^2) ]");
            Console.Write("Введіть n (n >= 2): ");
            if (int.TryParse(Console.ReadLine(), out int n))
            {
                try
                {
                    MyFrac prod = MyFrac.CalcSum2(n);
                    Console.WriteLine($"Обчислено добуток для n={n}: {prod}");
                }
                catch (InvalidSeriesLimitException ex)
                {
                    int fixedN = Math.Max(ex.SuggestedValue, Math.Abs(ex.InvalidValue));
                    Console.WriteLine($"Попередження: {ex.Message}");
                    Console.WriteLine($"Автоматичне виправлення: замінюємо n = {ex.InvalidValue} на n = {fixedN}.");
                    MyFrac prod = MyFrac.CalcSum2(fixedN);
                    Console.WriteLine($"Обчислено добуток для n={fixedN}: {prod}");
                }
            }
            else
            {
                Console.WriteLine("Некоректне ціле число!");
            }
        }

        private static void TestIntegerPart()
        {
            Console.WriteLine("[ 8. Форматування з цілою частиною ]");
            MyFrac f1 = new MyFrac(17, 7);
            MyFrac f2 = new MyFrac(-17, 7);
            MyFrac f3 = new MyFrac(3, 5);

            Console.WriteLine($"17/7  -> {f1.ToStringWithIntegerPart()}");
            Console.WriteLine($"-17/7 -> {f2.ToStringWithIntegerPart()}");
            Console.WriteLine($"3/5   -> {f3.ToStringWithIntegerPart()}");
        }

        private static void TestImmutability()
        {
            Console.WriteLine("[ 9. Перевірка незмінності початкових дробів ]");
            MyFrac a = new MyFrac(1, 2);
            MyFrac b = new MyFrac(1, 3);
            MyFrac c = a + b;
            Console.WriteLine($"A={a}, B={b}, C=A+B={c}");
        }

        private static MyFrac ReadFractionFromConsole(string prompt)
        {
            Console.WriteLine(prompt);
            while (true)
            {
                try
                {
                    Console.Write("  Чисельник: ");
                    long nom = long.Parse(Console.ReadLine()!);
                    Console.Write("  Знаменник: ");
                    long denom = long.Parse(Console.ReadLine()!);

                    return new MyFrac(nom, denom);
                }
                catch (FormatException)
                {
                    Console.WriteLine("  Помилка формату: введіть ціле число! Спробуйте ще раз.");
                }
                catch (ZeroDenominatorException ex)
                {
                    Console.WriteLine($"  Помилка створення дробу: {ex.Message} Спробуйте ввести знаменник знову.");
                }
            }
        }
    }
}