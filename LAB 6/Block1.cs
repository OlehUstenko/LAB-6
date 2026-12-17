namespace LAB_6
{
    internal class Block1
    {
        private const string NoFileLog = "no_file.txt";
        private const string BadDataLog = "bad_data.txt";
        private const string OverflowLog = "overflow.txt";

        private readonly List<string> noFiles;
        private readonly List<string> badDataFiles;
        private readonly List<string> overflowFiles;

        private long sumOfProducts;
        private int validFilesCount;
        public Block1()
        {
            noFiles = new List<string>();
            badDataFiles = new List<string>();
            overflowFiles = new List<string>();
            sumOfProducts = 0;
            validFilesCount = 0;
        }
        public void InitializeOutputFiles()
        {
            try
            {
                File.WriteAllText(NoFileLog, string.Empty);
                File.WriteAllText(BadDataLog, string.Empty);
                File.WriteAllText(OverflowLog, string.Empty);
            }
            catch (Exception ex)
            {
                throw new IOException($"Критична помилка: не вдалося створити або оновити один із результуючих файлів ({NoFileLog}, {BadDataLog}, {OverflowLog}).", ex);
            }
        }

        public void ProcessSingleFile(string fileName)
        {
            try
            {
                using var reader = new StreamReader(fileName);
                string line1 = reader.ReadLine();
                string line2 = reader.ReadLine();

                int firstNumber = int.Parse(line1);
                int secondNumber = int.Parse(line2);

                try
                {
                    int product = checked(firstNumber * secondNumber);
                    sumOfProducts += product;
                    validFilesCount++;
                }
                catch (OverflowException)
                {
                    overflowFiles.Add(fileName);
                }
            }
            catch (FileNotFoundException)
            {
                noFiles.Add(fileName);
            }
            catch (FormatException)
            {
                badDataFiles.Add(fileName);
            }
            catch (ArgumentNullException)
            {
                badDataFiles.Add(fileName);
            }
            catch (OverflowException)
            {
                badDataFiles.Add(fileName);
            }
        }

        public void SaveReportFiles()
        {
            File.WriteAllLines(NoFileLog, noFiles);
            File.WriteAllLines(BadDataLog, badDataFiles);
            File.WriteAllLines(OverflowLog, overflowFiles);
        }

        public double GetAverageProduct()
        {
            int checkNonZero = 1 / validFilesCount; //перевірка на нуль через виняток 
            return (double)sumOfProducts / validFilesCount;
        }

    }
}
