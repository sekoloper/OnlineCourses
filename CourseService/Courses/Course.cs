namespace CourseService.Courses;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description  { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public Guid? TeacherId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int PassingScore { get; set; }

    public List<Material> Materials { get; set; } = new();
    public List<Assignment> Assignments { get; set; } = new();
}