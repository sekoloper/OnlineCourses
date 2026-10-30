namespace CourseService.Courses;

public class PhotoMaterialFactory : MaterialFactory
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
    
    public override Material Create(string title, string url)
    {
        var extension = Path.GetExtension(url).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("Фото должно быть в формате .jpg, .jpeg или .png");

        return new PhotoMaterial { Title = title, Url = url };
    }
}