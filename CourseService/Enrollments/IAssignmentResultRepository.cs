namespace CourseService.Enrollments;

public interface IAssignmentResultRepository
{
    AssignmentResult Add(AssignmentResult result);

    AssignmentResult? Find(Guid assignmentId, Guid studentId);

    IReadOnlyList<AssignmentResult> GetByStudentAndCourse(Guid studentId, Guid courseId);

    void Save();
}
