namespace CourseService.Enrollments;

public class AssignmentResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CourseId { get; set; }
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public decimal Grade { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
