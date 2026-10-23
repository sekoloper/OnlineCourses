namespace CourseService.Courses;

public class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title  { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly Deadline { get; set; }
}