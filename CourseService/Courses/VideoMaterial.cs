namespace CourseService.Courses;

public class VideoMaterial : Material
{
    public override string Type { get; } = "video";

    public override Material Clone()
    {
        return new VideoMaterial()
        {
                        Title = Title,
                        Url = Url,
        };
    }
}