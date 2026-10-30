namespace CourseService.Courses;

public abstract class MaterialFactory
{
    public abstract Material Create(string title, string url);
}