using System;
using System.Collections.Generic;
using System.Linq;

namespace EducationSystem
{
    public class Person
    {
        public string FullName { get; protected set; }
        public int Age { get; protected set; }

        public Person(string fullName, int age)
        {
            FullName = fullName;
            Age = age;
        }
    }

    public class Student : Person
    {
        public string Group { get; }
        private readonly List<int> _grades = new();

        public Student(string fullName, int age, string group) : base(fullName, age) => Group = group;

        public void ReceiveGrade(int grade)
        {
            if (grade < 2 || grade > 5) throw new ArgumentException("Оценка должна быть от 2 до 5.");
            _grades.Add(grade);
        }

        public IReadOnlyList<int> GetGrades() => _grades.AsReadOnly();

        public double GetAverage() => _grades.Count == 0 ? 0 : _grades.Average();
    }

    public class Teacher : Person
    {
        public string Subject { get; }
        public List<Student> Students { get; } = new();

        public Teacher(string fullName, int age, string subject) : base(fullName, age) => Subject = subject;

        public void ConductLesson() => Console.WriteLine($"Учитель {FullName} провел занятие по предмету '{Subject}'.");

        public void GiveGrade(Student student, int grade)
        {
            if (!Students.Contains(student)) throw new InvalidOperationException("Студент не числится у данного учителя.");
            student.ReceiveGrade(grade);
            Console.WriteLine($"{FullName} поставил оценку {grade} студенту {student.FullName}.");
        }
    }

    public class MUP
    {
        public string Name { get; }
        private readonly List<Teacher> _teachers = new();
        private readonly List<Student> _students = new();

        public MUP(string name) => Name = name;

        public void AddTeacher(Teacher teacher) => _teachers.Add(teacher);
        public void AddStudent(Student student) => _students.Add(student);

        public void OrganizeLesson(Teacher teacher, IEnumerable<Student> students)
        {
            foreach (var student in students)
            {
                if (!_students.Contains(student)) AddStudent(student);
                if (!teacher.Students.Contains(student)) teacher.Students.Add(student);
            }
            teacher.ConductLesson();
        }

        public void PrintAll()
        {
            Console.WriteLine($"\n=== {Name} ===");
            Console.WriteLine("Учителя:");
            foreach (var t in _teachers) Console.WriteLine($"- {t.FullName} ({t.Subject})");
            Console.WriteLine("Студенты:");
            foreach (var s in _students) Console.WriteLine($"- {s.FullName} ({s.Group}), ср. балл: {s.GetAverage():F2}");
        }
    }

    class Program
    {
        static void Main()
        {
            var mup = new MUP("МУП «Знание»");

            var teacher = new Teacher("Иванов И.И.", 45, "Программирование");
            var student1 = new Student("Петров П.П.", 18, "Группа ИТ-101");
            var student2 = new Student("Сидорова А.А.", 19, "Группа ИТ-101");

            mup.AddTeacher(teacher);
            mup.AddStudent(student1);
            mup.AddStudent(student2);

            mup.OrganizeLesson(teacher, new[] { student1, student2 });

            teacher.GiveGrade(student1, 5);
            teacher.GiveGrade(student2, 4);

            Console.WriteLine($"Оценки {student1.FullName}: {string.Join(", ", student1.GetGrades())}");
            Console.WriteLine($"Средний балл {student1.FullName}: {student1.GetAverage():F2}");

            mup.PrintAll();
        }
    }
}