using CourseService.Courses;

namespace CourseService.Enrollments;

public record ClosingResult(int ExpiredCourses, int FailedEnrollments);

// Завершение курсов по дате: записи, не дошедшие до результата к концу курса, получают статус «не пройден»
public class CourseClosingService
{
    private readonly ICourseRepository _courses;
    private readonly IEnrollmentRepository _enrollments;

    public CourseClosingService(ICourseRepository courses, IEnrollmentRepository enrollments)
    {
        _courses = courses;
        _enrollments = enrollments;
    }

    // Закрывает один курс. Возвращает число записей, переведённых в «не пройден»
    public int CloseCourse(Course course, DateOnly today)
    {
        // Курс, который заканчивается сегодня, ещё идёт (так же, как при записи на курс)
        if (course.EndDate >= today)
            throw new InvalidOperationException("Курс ещё не закончился.");

        var failed = 0;
        foreach (var enrollment in _enrollments.GetByCourse(course.Id))
        {
            // Завершённые и уже проваленные записи не трогаем
            if (enrollment.Status is not ("enrolled" or "inProgress"))
                continue;

            enrollment.Fail();
            _enrollments.Save();
            failed++;
        }

        return failed;
    }

    // Закрывает все курсы, срок которых вышел
    public ClosingResult CloseExpiredCourses(DateOnly today)
    {
        var expired = _courses.GetAll().Where(c => c.EndDate < today).ToList();
        var failed = expired.Sum(c => CloseCourse(c, today));
        return new ClosingResult(expired.Count, failed);
    }
}
