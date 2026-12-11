using CourseService.Courses;

namespace CourseService.Enrollments;

public record StatusCounts(int Total, int Enrolled, int InProgress, int Completed, int Failed);

public record CourseStatistics(
    Guid CourseId, string Title, Guid? TeacherId, StatusCounts Enrollments, decimal CompletionRate);

public record PlatformStatistics(
    int Courses, StatusCounts Enrollments, decimal CompletionRate, IReadOnlyList<CourseStatistics> ByCourse);

// Статистика для администратора по данным Сервиса курса
public class CourseStatisticsService
{
    private readonly ICourseRepository _courses;
    private readonly IEnrollmentRepository _enrollments;

    public CourseStatisticsService(ICourseRepository courses, IEnrollmentRepository enrollments)
    {
        _courses = courses;
        _enrollments = enrollments;
    }

    public PlatformStatistics Calculate()
    {
        var courses = _courses.GetAll();

        var byCourse = courses
            .Select(c =>
            {
                var counts = Count(_enrollments.GetByCourse(c.Id));
                return new CourseStatistics(c.Id, c.Title, c.TeacherId, counts, Rate(counts.Completed, counts.Total));
            })
            .ToList();

        var total = new StatusCounts(
            byCourse.Sum(c => c.Enrollments.Total),
            byCourse.Sum(c => c.Enrollments.Enrolled),
            byCourse.Sum(c => c.Enrollments.InProgress),
            byCourse.Sum(c => c.Enrollments.Completed),
            byCourse.Sum(c => c.Enrollments.Failed));

        return new PlatformStatistics(courses.Count, total, Rate(total.Completed, total.Total), byCourse);
    }

    private static StatusCounts Count(IReadOnlyList<Enrollment> enrollments) => new(
        enrollments.Count,
        enrollments.Count(e => e.Status == "enrolled"),
        enrollments.Count(e => e.Status == "inProgress"),
        enrollments.Count(e => e.Status == "completed"),
        enrollments.Count(e => e.Status == "failed"));

    // Доля завершивших в процентах. Если записей нет, 0 (без деления на ноль)
    private static decimal Rate(int part, int whole) =>
        whole == 0 ? 0m : Math.Round(part * 100m / whole, 1);
}
