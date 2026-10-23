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
                                                        new Material { Title = "Введение", Url = "https://example.com/csharp/intro.mp4"},
                                                        new Material { Title = "Типы данных", Url = "https://example.com/csharp/types"},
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
                                        Title = "Основы C++",
                                        Description = "Базовый курс по языку C++",
                                        Topic = "Программирование",
                                        StartDate = new DateOnly(2026, 11, 2),
                                        EndDate = new DateOnly(2027, 2, 1),
                                        PassingScore = 60,
                                        Materials = new List<Material>
                                        {
                                                        new Material { Title = "Введение", Url = "https://example.com/cpp/intro.mp4"},
                                                        new Material { Title = "Типы данных", Url = "https://example.com/cpp/types"},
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
    public void Add(Course course) => _courses.Add(course);
}