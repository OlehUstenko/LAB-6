using static LAB_6.B2remake;

namespace LAB_6
{
    internal static class StudentsTests
    {
        public static void Run()
        {
            Console.WriteLine();
            Console.WriteLine("  ПІДБЛОК 2.2: ОБРОБКА ФАЙЛУ ЗІ СТУДЕНТАМИ (Варіант 14)");
            Console.WriteLine();

            StudentService service = new StudentService();
            string filePath = "input.txt";
            int attempts = 0;

            while (true)
            {
                try
                {
                    List<Student> students = service.ReadStudentsFromFile(filePath);
                    Console.WriteLine($"Зчитано студентів з файлу '{filePath}': {students.Count}\n");
                    service.ProcessVariant14(students);
                    break;
                }
                catch (InvalidStudentMarkException ex)
                {
                    Console.WriteLine($"[Помилка оцінки] {ex.Message}");
                    Console.WriteLine("Виправте оцінку у файлі або вкажіть шлях до іншого файлу (або 'exit' для виходу): ");
                }
                catch (InvalidStudentFormatException ex)
                {
                    Console.WriteLine($"[Помилка формату рядка #{ex.LineNumber}] {ex.Message}");
                    Console.WriteLine("Вкажіть шлях до коректного файлу (або 'exit' для виходу): ");
                }
                catch (StudentDataException ex)
                {
                    Console.WriteLine($"[Помилка даних] {ex.Message}");
                    Console.WriteLine("Введіть інший шлях до файлу (або 'exit' для виходу): ");
                }

                attempts++;
                if (attempts >= 3)
                {
                    Console.WriteLine("\nКритична помилка: перевищено ліміт спроб завантаження валідного файлу. Програма припиняє роботу.");
                    Environment.Exit(1);
                }

                string? input = Console.ReadLine();
                if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                    break;

                if (!string.IsNullOrWhiteSpace(input))
                    filePath = input.Trim();
            }

            Console.WriteLine("\nНатисніть Enter, щоб повернутися назад...");
            Console.ReadLine();
        }
    }
}