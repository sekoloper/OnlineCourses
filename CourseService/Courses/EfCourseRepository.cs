using CourseService.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Courses;

public class EfCourseRepository : ICourseRepository
{
    private readonly CourseDbContext _db;
    public EfCourseRepository(CourseDbContext context)
    {
        _db = context;
    }
    
    public IReadOnlyList<Course> GetAll() =>
        _db.Courses
                        .Include(c => c.Materials)
                        .Include(c => c.Assignments)
                        .ToList();

    public Course? GetById(Guid id) =>
        _db.Courses
                        .Include(c => c.Materials)
                        .Include(c => c.Assignments)
                        .FirstOrDefault(c => c.Id == id);

    public Course Add(Course course)
    {
        _db.Courses.Add(course);
        _db.SaveChanges();
        return course;
    }

    public void Save()
    {
        _db.SaveChanges();
    }

    public bool Delete(Guid id)
    {
        var course = _db.Courses.FirstOrDefault(c => c.Id == id);
        if (course == null)
            return false;
        _db.Courses.Remove(course);
        _db.SaveChanges();
        return true;
    }
}