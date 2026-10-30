namespace CourseService.Courses;

public class CourseContentProvider : ICourseContentProvider
{
    private readonly ICourseRepository _courses;
    public CourseContentProvider(ICourseRepository courses) => _courses = courses;

    public IReadOnlyList<Material> GetMaterials(Guid courseId, Guid studentId)
    {
        var course = _courses.GetById(courseId);
        if (course is null) throw new KeyNotFoundException("Курс не найден.");
        return course.Materials;
    }
}