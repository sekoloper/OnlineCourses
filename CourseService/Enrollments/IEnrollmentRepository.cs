namespace CourseService.Enrollments;

public interface IEnrollmentRepository
{
    Enrollment Add(Enrollment enrollment);
    Enrollment? GetById(Guid id);
    Enrollment? Find(Guid studentId, Guid courseId);
    void Save();
    IReadOnlyList<Enrollment> GetByCourse(Guid courseId);
    IReadOnlyList<Enrollment> GetByStudent(Guid studentId);
}