using CourseService.Courses;
using CourseService.Grading;


namespace CourseService.Enrollments;

public class CourseCompletionFacade
{
    private readonly IEnrollmentRepository _enrollments;
    private readonly ICourseRepository _courses;
    private readonly GradeStrategyProvider _strategies;

    public CourseCompletionFacade(
                    IEnrollmentRepository enrollments,
                    ICourseRepository courses,
                    GradeStrategyProvider strategies)
    {
        _enrollments = enrollments;
        _courses = courses;
        _strategies = strategies;
    }
    
    public EvaluationResult Evaluate(Guid enrollmentId, string strategyName, IReadOnlyList<decimal> grades)
    {
        var enrollment = _enrollments.GetById(enrollmentId);
        if (enrollment == null)
            throw new KeyNotFoundException($"Зачисление с id {enrollmentId} не найдено");
        var course = _courses.GetById(enrollment.CourseId);
        if (course == null)
            throw new KeyNotFoundException($"Курс с id {enrollment.CourseId} не найден");
        var strategy = _strategies.GetStrategy(strategyName);
        var finalGrade = strategy.Calculate(grades);
        var passed = finalGrade >= course.PassingScore;
        if (passed)
        {
            enrollment.Complete();
            _enrollments.Save();
        }
        return new EvaluationResult(Math.Round(finalGrade, 2), course.PassingScore, passed, enrollment.Status);
    }
}