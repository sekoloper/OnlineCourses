namespace CourseService.Enrollments;

public class InMemoryEnrollmentRepository : IEnrollmentRepository
{
    private readonly List<Enrollment> _enrollments = new();

    public Enrollment? GetById(Guid id) =>  _enrollments.FirstOrDefault(e => e.Id == id);

    public Enrollment Add(Enrollment enrollment)
    {
        _enrollments.Add(enrollment);
        return enrollment;
    }

    public Enrollment? Find(Guid studentId, Guid courseId)
    {
        return _enrollments.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);
    }

    public void Save()
    {
        
    }

    public IReadOnlyList<Enrollment> GetByCourse(Guid courseId)
    {
        return _enrollments.Where(e => e.CourseId == courseId).ToList();
    }

    public IReadOnlyList<Enrollment> GetByStudent(Guid studentId)
    {
        return _enrollments.Where(e => e.StudentId == studentId).ToList();
    }
}