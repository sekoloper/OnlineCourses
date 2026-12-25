using System.ComponentModel.DataAnnotations;

namespace CourseService.Enrollments;

public class RegisterResultRequest
{
    public Guid CourseId { get; set; }
    public Guid StudentId { get; set; }
    public Guid AssignmentId { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal Grade { get; set; }
}

public record ResultRegistration(
    decimal Grade,
    bool AllAssignmentsGraded,
    decimal? FinalGrade,
    bool Completed,
    string Status);
