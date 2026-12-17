namespace LAB_6
{
    internal static class Block2MenuRunner
    {
        public static void Run()
        {
            bool backToMain = false;

            while (!backToMain)
            {
                Console.WriteLine();
                Console.WriteLine("    БЛОК 2: ВЛАСНІ ВИНЯТКИ (ДРОБИ ТА СТУДЕНТИ)");
                Console.WriteLine("1. Підблок 2.1: Робота з дробами (Клас MyFrac)");
                Console.WriteLine("2. Підблок 2.2: Аналіз успішності студентів (Варіант 14)");
                Console.WriteLine("0. Повернутися до вибору блоку ЛР №6");
                Console.WriteLine();
                Console.Write("Оберіть пункт меню (0-2): ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        FractionsTests.Run();
                        break;
                    case "2":
                        StudentsTests.Run();
                        break;
                    case "0":
                        backToMain = true;
                        break;
                    default:
                        Console.WriteLine("Помилка: невірний пункт меню!");
                        break;
                }
            }
        }
    }
}