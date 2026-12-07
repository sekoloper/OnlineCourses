using SubmissionService.Data;

namespace SubmissionService.Submissions;

public class EfSubmissionRepository : ISubmissionRepository
{
    private readonly SubmissionDbContext _db;

    public EfSubmissionRepository(SubmissionDbContext db) => _db = db;

    public Submission Add(Submission submission)
    {
        _db.Submissions.Add(submission);
        _db.SaveChanges();
        return submission;
    }

    public Submission? GetById(Guid id) =>
        _db.Submissions.FirstOrDefault(s => s.Id == id);

    public Submission? Find(Guid assignmentId, Guid studentId) =>
        _db.Submissions.FirstOrDefault(s => s.AssignmentId == assignmentId && s.StudentId == studentId);

    public IReadOnlyList<Submission> GetByCourse(Guid courseId, Guid? assignmentId) =>
        _db.Submissions
            .Where(s => s.CourseId == courseId && (assignmentId == null || s.AssignmentId == assignmentId))
            .OrderBy(s => s.SubmittedAt)
            .ToList();

    public IReadOnlyList<Submission> GetByStudent(Guid studentId) =>
        _db.Submissions
            .Where(s => s.StudentId == studentId)
            .OrderByDescending(s => s.SubmittedAt)
            .ToList();

    public void Save() => _db.SaveChanges();
}
