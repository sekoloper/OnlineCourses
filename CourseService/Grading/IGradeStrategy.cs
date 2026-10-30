namespace CourseService.Grading;

public interface IGradeStrategy
{
    string Name { get; }
    decimal Calculate(IReadOnlyList<decimal> grades);
}