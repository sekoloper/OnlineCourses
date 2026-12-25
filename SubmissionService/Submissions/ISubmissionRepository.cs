namespace SubmissionService.Submissions;

public interface ISubmissionRepository
{
    Submission Add(Submission submission);
    Submission? GetById(Guid id);

    Submission? Find(Guid assignmentId, Guid studentId);

    IReadOnlyList<Submission> GetByCourse(Guid courseId, Guid? assignmentId);

    IReadOnlyList<Submission> GetByStudent(Guid studentId);

    void Save();
}
