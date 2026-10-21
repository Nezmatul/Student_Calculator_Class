
namespace StudentGradeCalculator
{
    public class GraduateStudent : Student
    {
        public string ResearchArea { get; }

        public GraduateStudent(
            string studentId,
            string firstName,
            string lastName,
            string researchArea)
            : base(studentId, firstName, lastName)
        {
            ResearchArea = researchArea;
        }

        public override string GetStudentType()
        {
            return "Graduate";
        }
    }
}
