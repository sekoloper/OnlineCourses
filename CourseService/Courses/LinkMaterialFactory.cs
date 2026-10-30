namespace CourseService.Courses;

public class LinkMaterialFactory : MaterialFactory
{
    public override Material Create(string title, string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
            throw new ArgumentException("Ссылка должна быть корректной.");

        return new LinkMaterial { Title = title, Url = url };
    }
}