using CourseService.Courses;

namespace CourseService.Enrollments;

// Принимает оценки за задания и сам определяет, когда курс завершён.
// Итоговую оценку и перевод записи в «завершён» делает Facade (CourseCompletionFacade).
public class CourseProgressService
{
    private const string DefaultStrategy = "average";

    private readonly IEnrollmentRepository _enrollments;
    private readonly IAssignmentResultRepository _results;
    private readonly CourseCompletionFacade _facade;

    public CourseProgressService(
        IEnrollmentRepository enrollments,
        IAssignmentResultRepository results,
        CourseCompletionFacade facade)
    {
        _enrollments = enrollments;
        _results = results;
        _facade = facade;
    }

    public ResultRegistration RegisterResult(Course course, Guid studentId, Guid assignmentId, decimal grade)
    {
        if (grade < 0 || grade > 100)
            throw new ArgumentException("Оценка должна быть от 0 до 100.");

        if (course.Assignments.All(a => a.Id != assignmentId))
            throw new KeyNotFoundException("Задание не найдено в этом курсе.");

        var enrollment = _enrollments.Find(studentId, course.Id)
            ?? throw new KeyNotFoundException("Студент не записан на этот курс.");

        SaveResult(course.Id, studentId, assignmentId, grade);

        // Первая оценённая работа означает, что студент приступил к курсу
        if (enrollment.Status == "enrolled")
        {
            enrollment.Start();
            _enrollments.Save();   // если у тебя метод называется Save(), замени
        }

        var results = _results.GetByStudentAndCourse(studentId, course.Id);
        var allGraded = course.Assignments.All(a => results.Any(r => r.AssignmentId == a.Id));

        // Курс завершается один раз: только если оценены все задания и запись ещё в процессе
        if (!allGraded || enrollment.Status != "inProgress")
            return new ResultRegistration(grade, allGraded, null, false, enrollment.Status);

        var grades = results.Select(r => r.Grade).ToList();
        var evaluation = _facade.Evaluate(enrollment.Id, DefaultStrategy, grades);

        return new ResultRegistration(grade, true, evaluation.FinalGrade, evaluation.Passed, evaluation.Status);
    }

    // Повторная оценка заменяет предыдущую
    private void SaveResult(Guid courseId, Guid studentId, Guid assignmentId, decimal grade)
    {
        var result = _results.Find(assignmentId, studentId);
        if (result is null)
        {
            _results.Add(new AssignmentResult
            {
                CourseId = courseId,
                AssignmentId = assignmentId,
                StudentId = studentId,
                Grade = grade
            });
            return;
        }

        result.Grade = grade;
        result.UpdatedAt = DateTime.UtcNow;
        _results.Save();
    }
}
