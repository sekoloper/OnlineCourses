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

    private string AccessToken => Request.Headers.Authorization.ToString()["Bearer ".Length..];

    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<IActionResult> Submit(SubmitRequest request)
    {
        var studentId = User.GetUserId();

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

    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public IActionResult GetMine() =>
        Ok(_repo.GetByStudent(User.GetUserId()).Select(ToResponse).ToList());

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

        var text = string.IsNullOrWhiteSpace(request.Comment)
            ? $"Ваша работа оценена: {request.Grade}/100."
            : $"Ваша работа оценена: {request.Grade}/100. Комментарий преподавателя: {request.Comment}";

        await _notifications.SendAsync(submission.StudentId, "Feedback", submission.Id, text, AccessToken);

        await _courses.RegisterResultAsync(
            submission.CourseId, submission.StudentId, submission.AssignmentId, request.Grade, AccessToken);

        return Ok(ToResponse(submission));
    }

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
