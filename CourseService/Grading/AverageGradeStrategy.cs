namespace CourseService.Grading;

public class AverageGradeStrategy : IGradeStrategy
{
    public string Name => "average";

    public decimal Calculate(IReadOnlyList<decimal> grades)
    {
        if (grades.Count == 0)
        {
            throw new ArgumentException("Нужна хотя бы одна оценка.");
        }
        return grades.Average();
    }
}