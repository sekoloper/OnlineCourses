using CourseService.Auth;
using CourseService.Courses;
using CourseService.Enrollments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseClosingController : ControllerBase
{
    private readonly ICourseRepository _courses;
    private readonly CourseClosingService _closing;

    public CourseClosingController(ICourseRepository courses, CourseClosingService closing)
    {
        _courses = courses;
        _closing = closing;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // Закрыть один курс вручную (преподаватель курса или администратор)
    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/close")]
    public IActionResult Close(Guid id)
    {
        var course = _courses.GetById(id);
        if (course is null)
            return NotFound();

        if (!User.IsInRole("Admin") && course.TeacherId != User.GetUserId())
            return StatusCode(StatusCodes.Status403Forbidden, "Вы не преподаватель этого курса.");

        try
        {
            var failed = _closing.CloseCourse(course, Today);
            return Ok(new { failedEnrollments = failed });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // Закрыть все курсы с истёкшим сроком (то же делает фоновая задача раз в час)
    [Authorize(Roles = "Admin")]
    [HttpPost("close-expired")]
    public IActionResult CloseExpired() => Ok(_closing.CloseExpiredCourses(Today));
}
