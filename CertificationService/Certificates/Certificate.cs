namespace CertificationService.Certificates;

public class Certificate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;   // получено из Сервиса пользователя
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public decimal FinalGrade { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
}
