
namespace StudentGradeCalculator
{
    public class UndergraduateStudent : Student
    {
        public string Major { get; }

        public UndergraduateStudent(
            string studentId,
            string firstName,
            string lastName,
            string major)
            : base(studentId, firstName, lastName)
        {
            Major = major;
        }

        public override string GetStudentType()
        {
            return "Undergraduate";
        }
    }
}
