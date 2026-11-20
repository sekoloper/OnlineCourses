using CourseService.Auth;
using CourseService.Courses;
using CourseService.Enrollments;
using CourseService.Grading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly ICourseRepository _courseRepo;
    private readonly IEnrollmentRepository _enrollmentRepo;
    private readonly CourseCompletionFacade _facade;

    public EnrollmentsController(
        ICourseRepository courseRepo,
        IEnrollmentRepository enrollmentRepo,
        CourseCompletionFacade facade)
    {
        _courseRepo = courseRepo;
        _enrollmentRepo = enrollmentRepo;
        _facade = facade;
    }

    [Authorize(Roles = "Student")]
    [HttpPost]
    public IActionResult Enroll(CreateEnrollmentRequest request)
    {
        var studentId = User.GetUserId();

        var course = _courseRepo.GetById(request.CourseId);
        var existing = _enrollmentRepo.Find(studentId, request.CourseId);

        var context = new EnrollmentContext
        {
            StudentId = studentId,
            Course = course,
            ExistingEnrollment = existing
        };

        var first = new CourseExistsHandler();
        first.SetNext(new CourseNotFinishedHandler())
            .SetNext(new NotAlreadyEnrolledHandler());

        try
        {
            first.Handle(context);

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = request.CourseId
            };

            _enrollmentRepo.Add(enrollment);
            return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Student")]
    [HttpGet]
    public IActionResult GetMine()
    {
        var enrollments = _enrollmentRepo.GetByStudent(User.GetUserId());

        var result = enrollments
            .Select(e => new
            {
                e.Id,
                e.CourseId,
                CourseTitle = _courseRepo.GetById(e.CourseId)?.Title,
                e.Status,
                e.EnrolledAt
            })
            .ToList();

        return Ok(result);
    }

    [Authorize(Roles = "Student")]
    [HttpPost("{id:guid}/start")]
    public IActionResult Start(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null)
            return NotFound();
        if (enrollment.StudentId != User.GetUserId())
            return Forbid();

        try
        {
            enrollment.Start();
            _enrollmentRepo.Save();
            return Ok(enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [Authorize]
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null)
            return NotFound();

        if (User.IsInRole("Student"))
        {
            if (enrollment.StudentId != User.GetUserId())
                return Forbid();
        }
        else if (!CanManageEnrollment(enrollment))
        {
            return Forbid();
        }

        return Ok(enrollment);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null)
            return NotFound();
        if (!CanManageEnrollment(enrollment))
            return Forbid();

        try
        {
            enrollment.Complete();
            _enrollmentRepo.Save();
            return Ok(enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/fail")]
    public IActionResult Fail(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null)
            return NotFound();
        if (!CanManageEnrollment(enrollment))
            return Forbid();

        try
        {
            enrollment.Fail();
            _enrollmentRepo.Save();
            return Ok(enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/evaluate")]
    public IActionResult Evaluate(Guid id, EvaluateRequest request)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null)
            return NotFound();
        if (!CanManageEnrollment(enrollment))
            return Forbid();

        try
        {
            return Ok(_facade.Evaluate(id, request.Strategy, request.Grades));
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
    }

    private bool CanManageEnrollment(Enrollment enrollment)
    {
        if (User.IsInRole("Admin"))
            return true;

        var course = _courseRepo.GetById(enrollment.CourseId);
        return course is not null
               && User.IsInRole("Teacher")
               && course.TeacherId == User.GetUserId();
    }
}
