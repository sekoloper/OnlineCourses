namespace CourseService.Courses;

public class Material
{
    public Guid Id  { get; set; } = Guid.NewGuid();
    public string Title   { get; set; } = string.Empty;
    public string Url { get; set; }  = string.Empty;
}