namespace SubmissionService.Submissions;

public interface ISubmissionRepository
{
    Submission Add(Submission submission);
    Submission? GetById(Guid id);

    // Сдача конкретного студента по конкретному заданию
    Submission? Find(Guid assignmentId, Guid studentId);

    // Все сдачи курса, при необходимости только по одному заданию
    IReadOnlyList<Submission> GetByCourse(Guid courseId, Guid? assignmentId);

    IReadOnlyList<Submission> GetByStudent(Guid studentId);

    void Save();
}
