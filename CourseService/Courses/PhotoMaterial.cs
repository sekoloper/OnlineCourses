namespace CourseService.Courses;

public class PhotoMaterial : Material
{
    public override string Type { get; } = "photo";

    public override Material Clone()
    {
        return new PhotoMaterial()
        {
                        Title = Title,
                        Url = Url,
        };
    }
}