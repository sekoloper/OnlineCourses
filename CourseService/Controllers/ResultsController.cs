using CourseService.Auth;
using CourseService.Courses;
using CourseService.Enrollments;
using CourseService.Integration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

// Сюда Сервис сдачи работ сообщает об оценке (токен преподавателя пересылается дальше)
[ApiController]
[Route("api/[controller]")]
public class ResultsController : ControllerBase
{
    private readonly ICourseRepository _courses;
    private readonly CourseProgressService _progress;
    private readonly ICertificationClient _certification;
    private readonly INotificationClient _notifications;

    public ResultsController(
        ICourseRepository courses,
        CourseProgressService progress,
        ICertificationClient certification,
        INotificationClient notifications)
    {
        _courses = courses;
        _progress = progress;
        _certification = certification;
        _notifications = notifications;
    }

    private string AccessToken => Request.Headers.Authorization.ToString()["Bearer ".Length..];

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    public async Task<IActionResult> Register(RegisterResultRequest request)
    {
        var course = _courses.GetById(request.CourseId);
        if (course is null)
            return NotFound("Курс не найден.");

        if (!User.IsInRole("Admin") && course.TeacherId != User.GetUserId())
            return StatusCode(StatusCodes.Status403Forbidden, "Вы не преподаватель этого курса.");

        ResultRegistration registration;
        try
        {
            registration = _progress.RegisterResult(course, request.StudentId, request.AssignmentId, request.Grade);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }

        if (registration.Completed)
            await AnnounceCompletionAsync(course, request.StudentId, registration.FinalGrade!.Value);

        return Ok(registration);
    }

    // Курс уже завершён и сохранён. Сбой соседей только пишется в лог и завершение не отменяет
    private async Task AnnounceCompletionAsync(Course course, Guid studentId, decimal finalGrade)
    {
        await _certification.IssueAsync(studentId, course.Id, course.Title, finalGrade, AccessToken);

        var text = $"Вы завершили курс «{course.Title}» с итоговой оценкой {finalGrade}. " +
                   "Удостоверение доступно в Сервисе сертификации.";
        await _notifications.SendAsync(studentId, "CourseCompleted", course.Id, text, AccessToken);
    }
}
