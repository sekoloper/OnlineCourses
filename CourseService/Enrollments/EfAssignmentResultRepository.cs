using CourseService.Data;

namespace CourseService.Enrollments;

public class EfAssignmentResultRepository : IAssignmentResultRepository
{
    private readonly CourseDbContext _db;

    public EfAssignmentResultRepository(CourseDbContext db) => _db = db;

    public AssignmentResult Add(AssignmentResult result)
    {
        _db.AssignmentResults.Add(result);
        _db.SaveChanges();
        return result;
    }

    public AssignmentResult? Find(Guid assignmentId, Guid studentId) =>
        _db.AssignmentResults.FirstOrDefault(r => r.AssignmentId == assignmentId && r.StudentId == studentId);

    public IReadOnlyList<AssignmentResult> GetByStudentAndCourse(Guid studentId, Guid courseId) =>
        _db.AssignmentResults
            .Where(r => r.StudentId == studentId && r.CourseId == courseId)
            .ToList();

    public void Save() => _db.SaveChanges();
}
