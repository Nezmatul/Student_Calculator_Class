
using System;

namespace StudentGradeCalculator
{
    internal class Program
    {
        private static void Main()
        {
            Console.WriteLine("Student Grade Calculator");
            Console.WriteLine("------------------------");

            Console.Write("Enter your student ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Enter your first name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Enter your last name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.WriteLine("1. Undergraduate");
            Console.WriteLine("2. Graduate");
            Console.Write("Select student type: ");
            string choice = Console.ReadLine() ?? "";

            Student student;

            if (choice == "1")
            {
                Console.Write("Enter major: ");
                string major = Console.ReadLine() ?? "";

                student = new UndergraduateStudent(id, firstName, lastName, major);
            }
            else if (choice == "2")
            {
                Console.Write("Enter research area: ");
                string researchArea = Console.ReadLine() ?? "";

                student = new GraduateStudent(id, firstName, lastName, researchArea);
            }
            else
            {
                Console.WriteLine("Invalid student type.");
                return;
            }

            Console.Write("How many grades will you enter? ");

            if (!int.TryParse(Console.ReadLine(), out int count) || count < 1)
            {
                Console.WriteLine("Enter a valid positive number.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter grade {i + 1} (0-100): ");

                if (!double.TryParse(
                    Console.ReadLine(), out double grade)
                    || double.IsNaN(grade)
                    || double.IsInfinity(grade)
                    || grade < 0 || grade > 100)
                {
                    Console.WriteLine(
                        "Invalid grade. Please enter a number from 0 to 100.");
                    i--;
                    continue;
                }

                student.AddGrade(grade);
            }

            Console.WriteLine("\nStudent Results");
            Console.WriteLine("------------------------");
            Console.WriteLine($"Student ID: {student.StudentId}");
            Console.WriteLine($"Name: {student.FullName}");
            Console.WriteLine($"Type: {student.GetStudentType()}");
            Console.WriteLine($"Grades: {string.Join(", ", student.Grades)}");
            Console.WriteLine($"Average: {student.CalculateAverage():F2}");
            Console.WriteLine($"Letter Grade: {student.GetLetterGrade()}");
        }
    }
}
