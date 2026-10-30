namespace CourseService.Grading;

public class DropLowestGradeStrategy : IGradeStrategy
{
    public string Name => "dropLowest";

    public decimal Calculate(IReadOnlyList<decimal> grades)
    {
        if (grades.Count == 0)
        {
            throw new ArgumentException("Нужна хотя бы одна оценка.");
        }

        if (grades.Count == 1)
        {
            return grades[0];
        }
        return grades.OrderBy(s => s).Skip(1).Average();
    }
}