
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGradeCalculator
{
    public abstract class Student
    {
        private readonly List<double> _grades = new();

        public string StudentId { get; }
        public string FirstName { get; }
        public string LastName { get; }

        public string FullName => $"{FirstName} {LastName}";

        public IReadOnlyList<double> Grades => _grades.AsReadOnly();

        protected Student(string studentId, string firstName,
                          string lastName)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("Your Student ID is required.");

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Your first name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Your last name is required.");

            StudentId = studentId;
            FirstName = firstName;
            LastName = lastName;
        }

        public void AddGrade(double grade)
        {
            if (grade < 0 || grade > 100 ||
                double.IsNaN(grade) || double.IsInfinity(grade))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(grade), "Grade must be between 0 and 100.");
            }

            _grades.Add(grade);
        }

        public double CalculateAverage()
        {
            return _grades.Count == 0 ? 0 : _grades.Average();
        }

        public string GetLetterGrade()
        {
            if (_grades.Count == 0)
                return "N/A";

            double average = CalculateAverage();

            if (average >= 90) return "A";
            if (average >= 80) return "B";
            if (average >= 70) return "C";
            if (average >= 60) return "D";

            return "F";
        }

        public abstract string GetStudentType();
    }
}
