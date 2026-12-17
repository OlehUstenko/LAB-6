namespace LAB_6
{
    //дроби 
    public class FractionException : Exception
    {
        public FractionException(string message) : base(message) { }
    }

    public class ZeroDenominatorException : FractionException
    {
        public ZeroDenominatorException()
            : base("Знаменник дробу не може дорівнювати нулю.") { }
    }

    public class InvalidSeriesLimitException : FractionException
    {
        public int InvalidValue { get; }
        public int SuggestedValue { get; }

        public InvalidSeriesLimitException(int invalidValue, int suggestedValue)
            : base($"Некоректна межа ряду n = {invalidValue}. Мінімально допустиме значення: {suggestedValue}.")
        {
            InvalidValue = invalidValue;
            SuggestedValue = suggestedValue;
        }
    }
    //студенти

    public class StudentDataException : Exception
    {
        public int LineNumber { get; }

        public StudentDataException(string message, int lineNumber = -1) : base(message)
        {
            LineNumber = lineNumber;
        }
    }

    public class InvalidStudentFormatException : StudentDataException
    {
        public InvalidStudentFormatException(string message, int lineNumber)
            : base(message, lineNumber) { }
    }

    public class InvalidStudentMarkException : InvalidStudentFormatException
    {
        public char BadMark { get; }

        public InvalidStudentMarkException(char badMark, int lineNumber)
            : base($"Неприпустима оцінка '{badMark}' у рядку {lineNumber}. Очікується '2'-'5' або '-'.", lineNumber)
        {
            BadMark = badMark;
        }
    }
}
