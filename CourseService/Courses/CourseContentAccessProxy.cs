using CourseService.Enrollments;

namespace CourseService.Courses;

public class CourseContentAccessProxy : ICourseContentProvider
{
    private readonly ICourseContentProvider _inner;
    private readonly IEnrollmentRepository _repo;

    public CourseContentAccessProxy(ICourseContentProvider inner, IEnrollmentRepository repo)
    {
        _inner = inner;
        _repo = repo;
    }

    public IReadOnlyList<Material> GetMaterials(Guid courseId, Guid studentId)
    {
        if (_repo.Find(studentId, courseId) is null)
            throw new UnauthorizedAccessException("Студент не записан на курс.");
        
        return _inner.GetMaterials(courseId, studentId);
    }
}