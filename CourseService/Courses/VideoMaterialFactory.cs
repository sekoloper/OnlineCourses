namespace CourseService.Courses;

public class VideoMaterialFactory : MaterialFactory
{
    private static readonly string[] AllowedExtensions = { ".mp4", ".webm" };
    
    public override Material Create(string title, string url)
    {
        var extension = Path.GetExtension(url).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("Видео должно быть в формате .mp4 или .webm");

        return new VideoMaterial { Title = title, Url = url };
    }
}