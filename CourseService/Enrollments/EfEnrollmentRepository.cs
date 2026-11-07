using CourseService.Data;

namespace CourseService.Enrollments;

public class EfEnrollmentRepository : IEnrollmentRepository
{
    private readonly CourseDbContext _db;
    public EfEnrollmentRepository(CourseDbContext db) => _db = db;

    public Enrollment Add(Enrollment enrollment)
    {
        _db.Enrollments.Add(enrollment);
        _db.SaveChanges();
        return enrollment;
    }

    public Enrollment? GetById(Guid id) =>
                    _db.Enrollments.FirstOrDefault(e => e.Id == id);

    public Enrollment? Find(Guid studentId, Guid courseId) => 
                    _db.Enrollments.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);

    public void Save()
    {
        _db.SaveChanges();
    }

    public IReadOnlyList<Enrollment> GetByCourse(Guid courseId)
    {
        return _db.Enrollments.Where(e => e.CourseId == courseId).ToList();
    }

    public IReadOnlyList<Enrollment> GetByStudent(Guid studentId)
    {
        return _db.Enrollments.Where(e => e.StudentId == studentId).ToList();
    }
}