using System.ComponentModel.DataAnnotations;

namespace SubmissionService.Submissions;

public class SubmitRequest
{
    public Guid CourseId { get; set; }
    public Guid AssignmentId { get; set; }

    [Required, MaxLength(10000)]
    public string Content { get; set; } = string.Empty;
}

public class GradeRequest
{
    [Range(typeof(decimal), "0", "100")]
    public decimal Grade { get; set; }

    [MaxLength(2000)]
    public string? Comment { get; set; }
}

public record SubmissionResponse(
    Guid Id,
    Guid CourseId,
    Guid AssignmentId,
    Guid StudentId,
    string Content,
    DateTime SubmittedAt,
    decimal? Grade,
    string? Comment,
    DateTime? GradedAt);
