using CourseService.Courses;
namespace CourseService.Enrollments;

public class EnrollmentContext
{
    public Guid StudentId { get; init; }
    public Course? Course { get; init; }
    public Enrollment? ExistingEnrollment { get; init; }
}