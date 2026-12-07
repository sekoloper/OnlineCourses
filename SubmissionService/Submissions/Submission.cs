namespace SubmissionService.Submissions;

public class Submission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CourseId { get; set; }
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public string Content { get; set; } = string.Empty;   // текст решения, файлы позже
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public decimal? Grade { get; set; }
    public string? Comment { get; set; }
    public Guid? GradedBy { get; set; }
    public DateTime? GradedAt { get; set; }
}