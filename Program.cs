using System;
using System.Collections.Generic;
using System.IO;

namespace lab4
{
    // интерфейсы
    public interface IIdentifiable
    {
        string GetId();
        string GetFullInfo();
    }

    public interface IAcademic
    {
        bool IsExcellent();
        double GetAverageScore();
    }
    public interface IFileOperations//для работы с файлами
    {
        void SaveToFile(string filename);
        void LoadFromFile(string filename);
    }
    //делегаты
    public delegate void StudentOperation(Student student);
    public delegate bool StudentCondition(Student student);

    public class Student : IIdentifiable, IAcademic, IFileOperations
    {
        public string Id;
        public string FullName;
        public Dictionary<string, int> Marks = new Dictionary<string, int>();

        public Student(string id, string fullName) { Id = id; FullName = fullName; }

        
        public string GetId() => Id;

        public string GetFullInfo()
        {
            return $"{FullName} (ID:{Id}), отличник: {IsExcellent()}, средний балл: {GetAverageScore():F2}";
        }

        // Реализация IAcademic
        public bool IsExcellent()
        {
            if (Marks.Count == 0) return false;
            foreach (var kv in Marks) if (kv.Value != 5) return false;
            return true;
        }

        public double GetAverageScore()
        {
            if (Marks.Count == 0) return 0;
            double sum = 0;
            foreach (var kv in Marks) sum += kv.Value;
            return sum / Marks.Count;
        }

        // Реализация IFileOperations
        public void SaveToFile(string filename)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filename, true))
                {
                    writer.WriteLine($"СТУДЕНТ: {FullName}");
                    writer.WriteLine($"ID: {Id}");
                    writer.WriteLine($"Отличник: {IsExcellent()}");
                    writer.WriteLine($"Средний балл: {GetAverageScore():F2}");
                    writer.WriteLine("Оценки:");
                    foreach (var mark in Marks)
                    {
                        writer.WriteLine($"  {mark.Key}: {mark.Value}");
                    }
                    writer.WriteLine(new string('-', 30));
                }
                Console.WriteLine($"Данные студента {FullName} сохранены в {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        public void LoadFromFile(string filename)
        {
            Console.WriteLine($"Загрузка данных для студента {FullName}...");
        }

        public override string ToString() => GetFullInfo();
    }

    public class Group
    {
        public string Name;
        public List<Student> Students = new List<Student>();
        public Group(string name) { Name = name; }
        public override string ToString() => $"Группа {Name}, студентов: {Students.Count}";
    }

    public class Course
    {
        public int Number;
        public List<Group> Groups = new List<Group>();
        public Course(int number) { Number = number; }
        public override string ToString() => $"Курс {Number}, групп: {Groups.Count}";
    }

    public class Institute
    {
        public string Name;
        public List<string> Subjects = new List<string>();
        public List<Course> Courses = new List<Course>();
        public Institute(string name) { Name = name; }

        public override string ToString() => $"Институт: {Name}, курсов: {Courses.Count}, предметов: {Subjects.Count}";
    }

    class Program
    {
        //методы для делегата StudentOperation
        static void DisplayStudentInfo(Student student)
        {
            Console.WriteLine($"--- DisplayStudentInfo ---");
            Console.WriteLine($"Студент: {student.FullName}");
            Console.WriteLine($"ID: {student.GetId()}");
            Console.WriteLine($"Полная информация: {student.GetFullInfo()}");
        }

        static void CheckAcademicStatus(Student student)
        {
            Console.WriteLine($"--- CheckAcademicStatus ---");
            Console.WriteLine($"Отличник: {student.IsExcellent()}");
            Console.WriteLine($"Средний балл: {student.GetAverageScore():F2}");
        }

        static void SaveStudentToFile(Student student)
        {
            Console.WriteLine($"--- SaveStudentToFile ---");
            student.SaveToFile("student_operations.txt");
        }

        static void CalculateStatistics(Student student)
        {
            Console.WriteLine($"--- CalculateStatistics ---");
            Console.WriteLine($"Количество предметов: {student.Marks.Count}");
            if (student.Marks.Count > 0)
            {
                Console.WriteLine("Оценки:");
                foreach (var mark in student.Marks)
                {
                    Console.WriteLine($"  {mark.Key}: {mark.Value}");
                }
            }
        }

        //методы для делегата StudentCondition
        static bool IsExcellentStudent(Student student)
        {
            return student.IsExcellent();
        }

        static bool HasGoodAverage(Student student)
        {
            return student.GetAverageScore() >= 4.0;
        }

        static bool HasEnoughSubjects(Student student)
        {
            return student.Marks.Count >= 2;
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //тестовый студент для демонстрации
            var student = new Student("S001", "Иванов Иван Иванович");
            student.Marks["Математика"] = 5;
            student.Marks["Программирование"] = 4;
            student.Marks["Физика"] = 5;

            Console.WriteLine(" ИНТЕРФЕЙСЫ");

            // работа через интерфейсы
            IIdentifiable identifiable = student;
            IAcademic academic = student;
            IFileOperations fileOps = student;

            Console.WriteLine($"IIdentifiable.GetId(): {identifiable.GetId()}");
            Console.WriteLine($"IIdentifiable.GetFullInfo(): {identifiable.GetFullInfo()}");
            Console.WriteLine($"IAcademic.IsExcellent(): {academic.IsExcellent()}");
            Console.WriteLine($"IAcademic.GetAverageScore(): {academic.GetAverageScore():F2}");
            fileOps.SaveToFile("test_student.txt");

            Console.WriteLine("\n  МНОГОАДРЕСНЫЙ ДЕЛЕГАТ ");

            // многоадр делегат
            StudentOperation multiDelegate = null;
            multiDelegate += DisplayStudentInfo;
            multiDelegate += CheckAcademicStatus;
            multiDelegate += SaveStudentToFile;
            multiDelegate += CalculateStatistics;

            // все методы делегата
            Console.WriteLine("Выполнение многоадресного делегата:");
            multiDelegate(student);

            Console.WriteLine("\n ДЕЛЕГАТЫ-УСЛОВИЯ");

            //тест делегатов условий
            StudentCondition condition = IsExcellentStudent;
            condition += HasGoodAverage;
            condition += HasEnoughSubjects;

            Console.WriteLine("Проверка условий:");
            Console.WriteLine($"Отличник: {IsExcellentStudent(student)}");
            Console.WriteLine($"Хороший средний балл (>=4.0): {HasGoodAverage(student)}");
            Console.WriteLine($"Достаточно предметов (>=2): {HasEnoughSubjects(student)}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }

}
