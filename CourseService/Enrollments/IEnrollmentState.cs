namespace CourseService.Enrollments;

public interface IEnrollmentState
{
    string Name { get; }
    void Start(Enrollment enrollment);
    void Complete(Enrollment enrollment);
    void Fail(Enrollment enrollment);
}