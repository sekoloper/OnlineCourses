namespace CourseService.Courses;

public class InMemoryCourseRepository : ICourseRepository
{
    private readonly List<Course> _courses = new();
    
    public IReadOnlyList<Course> GetAll() => _courses;
    public Course? GetById(Guid id) => _courses.FirstOrDefault(c => c.Id == id);
    public void Add(Course course) => _courses.Add(course);
}