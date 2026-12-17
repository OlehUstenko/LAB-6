namespace LAB_6
{
    internal class B2remake
    {
        public struct Student
        {
            public string surName;
            public string firstName;
            public string patronymic;
            public char sex;
            public string dateOfBirth;
            public char mathMark;
            public char physicsMark;
            public char informaticsMark;
            public int scholarship;
        }

        public class StudentService
        {
            public List<Student> ReadStudentsFromFile(string filePath)
            {
                if (!File.Exists(filePath))
                    throw new StudentDataException($"Файл '{filePath}' не знайдено.");

                var students = new List<Student>();
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    int lineNumber = i + 1;
                    string line = lines[i].Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length < 9)
                        throw new InvalidStudentFormatException($"Недостатньо полів (знайдено {parts.Length}, потрібно 9).", lineNumber);

                    if (!char.TryParse(parts[3], out char sex) || (sex != 'M' && sex != 'F' && sex != 'Ч' && sex != 'Ж'))
                        throw new InvalidStudentFormatException($"Некоректна стать '{parts[3]}'.", lineNumber);

                    char math = ParseAndValidateMark(parts[5], lineNumber);
                    char phys = ParseAndValidateMark(parts[6], lineNumber);
                    char info = ParseAndValidateMark(parts[7], lineNumber);

                    if (!int.TryParse(parts[8], out int scholarship) || scholarship < 0)
                        throw new InvalidStudentFormatException($"Некоректна стипендія '{parts[8]}'.", lineNumber);

                    students.Add(new Student
                    {
                        surName = parts[0],
                        firstName = parts[1],
                        patronymic = parts[2],
                        sex = sex,
                        dateOfBirth = parts[4],
                        mathMark = math,
                        physicsMark = phys,
                        informaticsMark = info,
                        scholarship = scholarship
                    });
                }

                if (students.Count == 0)
                    throw new StudentDataException("Файл не містить жодного запису про студентів.");

                return students;
            }

            private char ParseAndValidateMark(string rawMark, int lineNumber)
            {
                if (!char.TryParse(rawMark, out char mark))
                    throw new InvalidStudentFormatException($"Оцінка '{rawMark}' має бути одним символом.", lineNumber);

                if (mark != '-' && mark != '2' && mark != '3' && mark != '4' && mark != '5')
                    throw new InvalidStudentMarkException(mark, lineNumber);

                return mark;
            }

            private int GetMarkValue(char mark)
            {
                return mark == '-' ? 2 : mark - '0';
            }

            public void ProcessVariant14(List<Student> students)
            {
                if (students == null || students.Count == 0)
                    throw new StudentDataException("Список студентів порожній.");

                int totalMarksSum = 0;
                int totalGradesCount = students.Count * 3;

                foreach (var student in students)
                {
                    totalMarksSum += GetMarkValue(student.mathMark);
                    totalMarksSum += GetMarkValue(student.physicsMark);
                    totalMarksSum += GetMarkValue(student.informaticsMark);
                }

                double overallAverage = (double)totalMarksSum / totalGradesCount;
                Console.WriteLine($"Загальний середній бал: {overallAverage:F2}\n");
                Console.WriteLine("Студенти, чий середній бал вищий за загальний:");

                foreach (var student in students)
                {
                    int studentSum = GetMarkValue(student.mathMark) +
                                     GetMarkValue(student.physicsMark) +
                                     GetMarkValue(student.informaticsMark);

                    double studentAverage = (double)studentSum / 3;

                    if (studentAverage > overallAverage)
                    {
                        Console.WriteLine($"{student.surName,-20} | Сер. бал: {studentAverage:F2}");
                    }
                }
            }
        }
    }
}
