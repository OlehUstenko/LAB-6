namespace LAB_6
{
    internal static class Block1Runner
    {
        public static void Run()
        {
            Console.WriteLine("БЛОК 1: ОБРОБКА ТЕКСТОВИХ ФАЙЛІВ");
            var data = new Block1();

            try
            {
                data.InitializeOutputFiles();

                for (int i = 10; i <= 29; i++)
                {
                    data.ProcessSingleFile($"{i}.txt");
                }

                data.SaveReportFiles();

                try
                {
                    double average = data.GetAverageProduct();
                    Console.WriteLine($"Середнє арифметичне валідних добутків: {average}");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Жодного валідного добутку не знайдено — неможливо обчислити середнє арифметичне.");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}