namespace CourseService.Enrollments;

// Прогресс студента: оценка за одно задание курса.
// Оценку выставляет Сервис сдачи работ и сообщает её сюда, Сервис курса хранит только результат для расчёта завершения.
public class AssignmentResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CourseId { get; set; }
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public decimal Grade { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
