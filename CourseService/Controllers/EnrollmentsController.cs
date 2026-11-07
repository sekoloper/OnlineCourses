using CourseService.Courses;
using CourseService.Enrollments;
using CourseService.Grading;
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
                    CourseCompletionFacade facade
                    )
    {
        _courseRepo = courseRepo;
        _enrollmentRepo = enrollmentRepo;
        _facade = facade;
    }
    
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        return enrollment is null ? NotFound() : Ok(enrollment);
    }
    
    [HttpPost]
    public IActionResult Enroll(CreateEnrollmentRequest request)
    {
        var course = _courseRepo.GetById(request.CourseId);
        var existing = _enrollmentRepo.Find(request.StudentId, request.CourseId);

        var context = new EnrollmentContext
        {
                        StudentId = request.StudentId,
                        Course = course,
                        ExistingEnrollment = existing
        };

        var first = new CourseExistsHandler();
        first.SetNext(new CourseNotFinishedHandler())
                        .SetNext(new NotAlreadyEnrolledHandler());

        try
        {
            first.Handle(context);


            var enrollment = new Enrollment()
            {
                            StudentId = request.StudentId,
                            CourseId = request.CourseId,
            };
            
            _enrollmentRepo.Add(enrollment);
            return CreatedAtAction(nameof(GetById),  new { id = enrollment.Id }, enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("{id:guid}/start")]
    public IActionResult Start(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null) return NotFound();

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
    
    [HttpPost("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null) return NotFound();

        try
        {
            enrollment.Complete();
            return Ok(enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    [HttpPost("{id:guid}/fail")]
    public IActionResult Fail(Guid id)
    {
        var enrollment = _enrollmentRepo.GetById(id);
        if (enrollment is null) return NotFound();

        try
        {
            enrollment.Fail();
            return Ok(enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    [HttpPost("{id:guid}/evaluate")]
    public IActionResult Evaluate(Guid id, EvaluateRequest request)
    {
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
    
    [HttpGet]
    public IActionResult GetByStudent([FromQuery] Guid studentId)
    {
        if (studentId == Guid.Empty)
            return BadRequest("Нужно указать studentId.");

        var enrollments = _enrollmentRepo.GetByStudent(studentId);

        var result = enrollments.Select(e => new
        {
                        e.StudentId,
                        e.CourseId,
                        CourseTitle = _courseRepo.GetById(e.CourseId)?.Title,
                        e.Status,
                        e.EnrolledAt
        });
        
        return Ok(result);
    }
}