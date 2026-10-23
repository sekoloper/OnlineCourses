namespace CourseService.Courses;

public class Material : IPrototype<Material>
{
    public Guid Id  { get; set; } = Guid.NewGuid();
    public string Title   { get; set; } = string.Empty;
    public string Url { get; set; }  = string.Empty;

    public Material Clone()
    {
        return new Material
        {
            Title = Title,
            Url = Url
        };
    }
}