namespace CourseService.Courses;

public abstract class Material : IPrototype<Material>
{
    public Guid Id  { get; set; } = Guid.NewGuid();
    public abstract string Type { get; }
    public string Title   { get; set; } = string.Empty;
    public string Url { get; set; }  = string.Empty;
    
    
    public abstract Material Clone();
}