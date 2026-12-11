using CourseService.Enrollments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly CourseStatisticsService _statistics;

    public StatisticsController(CourseStatisticsService statistics) => _statistics = statistics;

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Get() => Ok(_statistics.Calculate());
}
