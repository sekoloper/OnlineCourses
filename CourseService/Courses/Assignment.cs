namespace CourseService.Courses;

public class Assignment : IPrototype<Assignment>
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title  { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly Deadline { get; set; }

    public Assignment Clone()
    {
        return new Assignment
        {
            Title = Title,
            Description = Description
        };
    }
}