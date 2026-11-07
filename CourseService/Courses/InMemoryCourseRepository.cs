namespace CourseService.Courses;

public class InMemoryCourseRepository : ICourseRepository
{
    private readonly List<Course> _courses = new();

    public InMemoryCourseRepository()
    {
        _courses.Add(new Course
            {
                Title = "Основы C#",
                Description = "Базовый курс по языку C#",
                Topic = "Программирование",
                StartDate = new DateOnly(2026, 11, 1),
                EndDate = new DateOnly(2027, 1, 31),
                PassingScore = 60,
                Materials = new List<Material>
                {
                    new VideoMaterial { Title = "Введение", Url = "https://example.com/csharp/intro.mp4"},
                    new LinkMaterial { Title = "Типы данных", Url = "https://example.com/csharp/types"},
                },
                Assignments = new List<Assignment>
                {
                    new Assignment()
                    {
                        Title = "Первая программа",
                        Description = "Написать консольное приложение",
                        Deadline =  new DateOnly(2026, 11, 15),
                    }
                }
            }
        );
        
        _courses.Add(new Course
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-111111111111"),
                Title = "Основы C++",
                Description = "Базовый курс по языку C++",
                Topic = "Программирование",
                StartDate = new DateOnly(2026, 11, 2),
                EndDate = new DateOnly(2027, 2, 1),
                PassingScore = 60,
                Materials = new List<Material>
                {
                    new VideoMaterial { Title = "Введение", Url = "https://example.com/cpp/intro.mp4"},
                    new LinkMaterial { Title = "Типы данных", Url = "https://example.com/cpp/types"},
                },
                Assignments = new List<Assignment>
                {
                    new Assignment()
                    {
                        Title = "Первая программа",
                        Description = "Написать консольное приложение",
                        Deadline =  new DateOnly(2026, 11, 16),
                    }
                }
            }
        );
    }
    
    public IReadOnlyList<Course> GetAll() => _courses;
    public Course? GetById(Guid id) => _courses.FirstOrDefault(c => c.Id == id);

    public Course Add(Course course)
    {
        _courses.Add(course);
        return course;
    }

    public void Save()
    {
    }

    public bool Delete(Guid id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course == null)
            return false;
        _courses.Remove(course);
        return true;
    }

    public IReadOnlyList<Course> Search(string? topic, string? text)
    {
        IEnumerable<Course> query = _courses;
        
        if (!string.IsNullOrWhiteSpace(topic))
            query = query.Where(c => c.Topic == topic);

        if (!string.IsNullOrWhiteSpace(text))
            query = query.Where(c => c.Title.Contains(text, StringComparison.OrdinalIgnoreCase));

        return query.ToList();
    }
}