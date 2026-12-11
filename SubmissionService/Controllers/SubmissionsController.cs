using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubmissionService.Auth;
using SubmissionService.Courses;
using SubmissionService.Notifications;
using SubmissionService.Submissions;

namespace SubmissionService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionRepository _repo;
    private readonly ICourseClient _courses;
    private readonly INotificationClient _notifications;

    public SubmissionsController(
        ISubmissionRepository repo,
        ICourseClient courses,
        INotificationClient notifications)
    {
        _repo = repo;
        _courses = courses;
        _notifications = notifications;
    }

    // Токен текущего пользователя (после [Authorize] заголовок точно есть) передаётся Сервису курса
    private string AccessToken => Request.Headers.Authorization.ToString()["Bearer ".Length..];

    // ---------- Студент ----------

    // Сдача решения. Повторная сдача до оценки заменяет решение
    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<IActionResult> Submit(SubmitRequest request)
    {
        var studentId = User.GetUserId();

        // Сервис курса проверяет, что студент записан на курс (иначе вернёт 403)
        var assignments = await _courses.GetAssignmentsAsync(request.CourseId, AccessToken);
        var error = MapCourseError(assignments.StatusCode);
        if (error is not null)
            return error;

        var assignment = assignments.Value!.FirstOrDefault(a => a.Id == request.AssignmentId);
        if (assignment is null)
            return NotFound("Задание не найдено в этом курсе.");

        if (DateOnly.FromDateTime(DateTime.UtcNow) > assignment.Deadline)
            return BadRequest("Срок сдачи задания истёк.");

        var existing = _repo.Find(request.AssignmentId, studentId);
        if (existing is not null)
        {
            if (existing.Grade is not null)
                return Conflict("Работа уже оценена, изменить её нельзя.");

            existing.Content = request.Content;
            existing.SubmittedAt = DateTime.UtcNow;
            _repo.Save();
            return Ok(ToResponse(existing));
        }

        var submission = new Submission
        {
            CourseId = request.CourseId,
            AssignmentId = request.AssignmentId,
            StudentId = studentId,
            Content = request.Content
        };

        _repo.Add(submission);
        return CreatedAtAction(nameof(GetById), new { id = submission.Id }, ToResponse(submission));
    }

    // Мои сдачи с оценками
    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public IActionResult GetMine() =>
        Ok(_repo.GetByStudent(User.GetUserId()).Select(ToResponse).ToList());

    // ---------- Просмотр одной сдачи: студент видит свою, преподаватель сдачи своего курса ----------

    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var submission = _repo.GetById(id);
        if (submission is null)
            return NotFound();

        if (User.IsInRole("Student"))
        {
            if (submission.StudentId != User.GetUserId())
                return Forbid();
        }
        else
        {
            var denied = await CheckManageAsync(submission.CourseId);
            if (denied is not null)
                return denied;
        }

        return Ok(ToResponse(submission));
    }

    // ---------- Преподаватель курса или администратор ----------

    // Сдачи курса (и при желании одного задания)
    [Authorize(Roles = "Teacher,Admin")]
    [HttpGet]
    public async Task<IActionResult> GetByCourse([FromQuery] Guid courseId, [FromQuery] Guid? assignmentId)
    {
        if (courseId == Guid.Empty)
            return BadRequest("Нужно указать courseId.");

        var denied = await CheckManageAsync(courseId);
        if (denied is not null)
            return denied;

        return Ok(_repo.GetByCourse(courseId, assignmentId).Select(ToResponse).ToList());
    }

    // Выставление оценки и комментария (повторно оценить можно)
    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/grade")]
    public async Task<IActionResult> Grade(Guid id, GradeRequest request)
    {
        var submission = _repo.GetById(id);
        if (submission is null)
            return NotFound();

        var denied = await CheckManageAsync(submission.CourseId);
        if (denied is not null)
            return denied;

        submission.Grade = request.Grade;
        submission.Comment = request.Comment;
        submission.GradedBy = User.GetUserId();
        submission.GradedAt = DateTime.UtcNow;
        _repo.Save();

        // Уведомляем студента. Оценка уже сохранена, поэтому сбой уведомления её не отменяет
        var text = string.IsNullOrWhiteSpace(request.Comment)
            ? $"Ваша работа оценена: {request.Grade}/100."
            : $"Ваша работа оценена: {request.Grade}/100. Комментарий преподавателя: {request.Comment}";

        await _notifications.SendAsync(submission.StudentId, "Feedback", submission.Id, text, AccessToken);

        // Сообщаем Сервису курса: он сохранит результат и сам определит, завершён ли курс
        await _courses.RegisterResultAsync(
            submission.CourseId, submission.StudentId, submission.AssignmentId, request.Grade, AccessToken);

        return Ok(ToResponse(submission));
    }

    // ---------- Вспомогательные методы ----------

    // null, если пользователь администратор или преподаватель этого курса. Иначе готовый ответ с ошибкой
    private async Task<IActionResult?> CheckManageAsync(Guid courseId)
    {
        var course = await _courses.GetCourseAsync(courseId, AccessToken);
        var error = MapCourseError(course.StatusCode);
        if (error is not null)
            return error;

        var isAdmin = User.IsInRole("Admin");
        var isOwner = course.Value!.TeacherId == User.GetUserId();

        if (isAdmin || isOwner)
            return null;

        return StatusCode(StatusCodes.Status403Forbidden, "Вы не преподаватель этого курса.");
    }

    private IActionResult? MapCourseError(HttpStatusCode status) => status switch
    {
        HttpStatusCode.OK => null,
        HttpStatusCode.NotFound => NotFound("Курс не найден."),
        HttpStatusCode.Unauthorized => Unauthorized(),
        HttpStatusCode.Forbidden => StatusCode(StatusCodes.Status403Forbidden, "Нет доступа к курсу."),
        _ => StatusCode(StatusCodes.Status503ServiceUnavailable, "Сервис курса недоступен.")
    };

    private static SubmissionResponse ToResponse(Submission s) => new(
        s.Id, s.CourseId, s.AssignmentId, s.StudentId,
        s.Content, s.SubmittedAt, s.Grade, s.Comment, s.GradedAt);
}
