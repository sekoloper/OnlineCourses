namespace CourseService.Courses;

public class LinkMaterial : Material
{
    public override string Type { get; } = "link";

    public override Material Clone()
    {
        return new LinkMaterial()
        {
                        Title = Title,
                        Url = Url,
        };
    }
}