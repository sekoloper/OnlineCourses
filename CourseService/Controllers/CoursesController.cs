using CourseService.Courses;
using CourseService.Enrollments;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    private readonly IEnrollmentRepository _enrollmentRepo;
    private readonly MaterialFactoryProvider _factoryProvider;
    private readonly ICourseContentProvider _contentProvider;
    public CoursesController(
                    ICourseRepository repo, 
                    IEnrollmentRepository enrollmentRepo,
                    MaterialFactoryProvider factoryProvider,
                    ICourseContentProvider  contentProvider
                    )
    {
        _repo = repo;
        _enrollmentRepo =  enrollmentRepo;
        _factoryProvider = factoryProvider;
        _contentProvider = contentProvider;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? topic,  [FromQuery] string? text) 
        => Ok(_repo.Search(topic, text));

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var course = _repo.GetById(id);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPost("{id:guid}/copy")]
    public IActionResult CloneById(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null) return NotFound();
        
        var copy = _repo.Add(course.Clone());
        return CreatedAtAction(nameof(GetById), new { id = copy.Id }, copy);
    }

    [HttpPost("{id:guid}/materials")]
    public IActionResult AddMaterial(Guid id, CreateMaterialRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null) return NotFound();

        try
        {
            var factory = _factoryProvider.GetFactory(request.Type);
            var material = factory.Create(request.Title, request.Url);
            course.Materials.Add(material);
            _repo.Save();
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, material);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    
    [HttpGet("{id:guid}/content")]
    public IActionResult GetContent(Guid id, [FromQuery] Guid studentId)
    {
        try
        {
            return Ok(_contentProvider.GetMaterials(id, studentId));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public IActionResult Create(CourseRequest request)
    {
        if (request.EndDate < request.StartDate)
            return BadRequest("Дата окончания не может быть раньше начала");
        Course newCourse = new Course()
        {
                        Title = request.Title,
                        Description = request.Description,
                        Topic = request.Topic,
                        TeacherId = request.TeacherId,
                        StartDate = request.StartDate,
                        EndDate = request.EndDate,
                        PassingScore = request.PassingScore

        };
        var created = _repo.Add(newCourse);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, CourseRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null) 
            return NotFound();

        if (request.EndDate < request.StartDate)
            return BadRequest("Дата окончания не может быть раньше даты начала.");
        
        course.Title = request.Title;
        course.Description = request.Description;
        course.Topic = request.Topic;
        course.TeacherId = request.TeacherId;
        course.StartDate = request.StartDate;
        course.EndDate = request.EndDate;
        course.PassingScore = request.PassingScore;

        _repo.Save();
        return Ok(course);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();

        if (_enrollmentRepo.GetByCourse(course.Id).Any())
            return Conflict("Нельзя удалить курс, на который есть записи.");

        _repo.Delete(id);
        return NoContent();
    }
    
    [HttpPost("{id:guid}/assignments")]
    public IActionResult AddAssignment(Guid id, AssignmentRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null) 
            return NotFound();
        if (request.Deadline > course.EndDate)
            return BadRequest("Срок выполнения не может быть позже даты окончания курса.");
        if (request.Deadline < course.StartDate)
            return BadRequest("Срок выполнения не может быть раньше даты начала курса.");
        
        Assignment assignment = new Assignment()
        {
                        Title = request.Title,
                        Description = request.Description,
                        Deadline = request.Deadline
        };
        
        course.Assignments.Add(assignment);
        _repo.Save();
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, assignment);
    }
    
    [HttpGet("{id:guid}/students")]
    public IActionResult GetStudents(Guid id)
    {
        if (_repo.GetById(id) is null)
            return NotFound();

        var enrollments = _enrollmentRepo.GetByCourse(id);

        var result = enrollments.Select(e => new
        {
                        e.StudentId,
                        e.Status,
                        e.EnrolledAt
        });
        return Ok(result);
    }
}