namespace LAB_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool exitApp = false;

            while (!exitApp)
            {
                Console.WriteLine("1. Блок 1: Обробка файлів 10.txt - 29.txt");
                Console.WriteLine("2. Блок 2: Дроби та Студенти");
                Console.WriteLine("3. Додаткове: Обчислювач RPN (зворотній польський запис)");
                Console.WriteLine("0. Вихід з програми");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Block1Runner.Run();
                        break;
                    case "2":
                        Block2MenuRunner.Run();
                        break;
                    case "3":
                        RpnRunner.Run();
                        break;
                    case "0":
                        exitApp = true;
                        Console.WriteLine("Роботу завершено.");
                        break;
                    default:
                        Console.WriteLine("Помилка: невірний пункт меню!");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}