namespace CourseService.Courses;

public class LoggingCourseRepository : ICourseRepository
{
    private readonly ICourseRepository _inner;
    private readonly ILogger<LoggingCourseRepository> _logger;

    public LoggingCourseRepository(ICourseRepository inner, ILogger<LoggingCourseRepository> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public IReadOnlyList<Course> GetAll()
    {
        _logger.LogInformation("Получение списка курсов");
        return _inner.GetAll();
    }

    public Course? GetById(Guid id)
    {
        _logger.LogInformation($"Получение курса по id {id}");
        return _inner.GetById(id);
    }

    public Course Add(Course course)
    {
        _logger.LogInformation("Создание курса");
        return _inner.Add(course);
    }

    public void Save()
    {
        _logger.LogInformation("Сохранение изменений по курсам");
        _inner.Save();
    }

    public bool Delete(Guid id)
    {
        _logger.LogInformation($"Удаление курса по id {id}");
        return _inner.Delete(id);
    }

    public IReadOnlyList<Course> Search(string? topic, string? text)
    {
        _logger.LogInformation($" Поиск курсов по теме '{topic}' и названию '{text}'");
        return _inner.Search(topic, text);
    }
}