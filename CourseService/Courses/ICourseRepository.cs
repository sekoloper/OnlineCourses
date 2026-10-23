namespace CourseService.Courses;

public interface ICourseRepository
{
    IReadOnlyList<Course> GetAll();
    Course? GetById(Guid id);
    void Add(Course course);
}