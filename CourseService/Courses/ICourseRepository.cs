namespace CourseService.Courses;

public interface ICourseRepository
{
    IReadOnlyList<Course> GetAll();
    Course? GetById(Guid id);
    Course Add(Course course);
    void Save();
    bool Delete(Guid id);
    IReadOnlyList<Course> Search(string? topic, string? text);
}