namespace CourseService.Enrollments;

// Фоновая задача: при старте и далее раз в час закрывает курсы, срок которых вышел
public class CourseClosingWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<CourseClosingWorker> _logger;

    public CourseClosingWorker(IServiceScopeFactory scopes, ILogger<CourseClosingWorker> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));

        do
        {
            try
            {
                // Репозитории живут «на время запроса», поэтому для каждого прохода создаём свою область
                using var scope = _scopes.CreateScope();
                var closing = scope.ServiceProvider.GetRequiredService<CourseClosingService>();

                var result = closing.CloseExpiredCourses(DateOnly.FromDateTime(DateTime.Today));
                if (result.FailedEnrollments > 0)
                    _logger.LogInformation(
                        "Завершены по дате: курсов с истёкшим сроком {Courses}, записей переведено в «не пройден» {Enrollments}",
                        result.ExpiredCourses, result.FailedEnrollments);
            }
            catch (Exception ex)
            {
                // Сбой одной проверки не должен останавливать задачу
                _logger.LogError(ex, "Не удалось закрыть курсы с истёкшим сроком");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
