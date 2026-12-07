using CourseService.Auth;
using CourseService.Courses;
using CourseService.Enrollments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    private readonly MaterialFactoryProvider _factoryProvider;
    private readonly ICourseContentProvider _contentProvider;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUserClient _users;

    public CoursesController(
        ICourseRepository repo,
        MaterialFactoryProvider factoryProvider,
        ICourseContentProvider contentProvider,
        IEnrollmentRepository enrollmentRepository,
        IUserClient users)
    {
        _repo = repo;
        _factoryProvider = factoryProvider;
        _contentProvider = contentProvider;
        _enrollmentRepository = enrollmentRepository;
        _users = users;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? topic, [FromQuery] string? text)
        => Ok(_repo.Search(topic, text).Select(ToSummary).ToList());
    
    [Authorize]
    [HttpGet("{id:guid}/assignments")]
    public IActionResult GetAssignments(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();

        var allowed = User.IsInRole("Student")
                        ? _enrollmentRepository.Find(User.GetUserId(), id) is not null
                        : CanManage(course);
        if (!allowed)
            return Forbid();

        return Ok(course.Assignments
                        .Select(a => new { a.Id, a.Title, a.Description, a.Deadline })
                        .ToList());
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();

        return Ok(CanManage(course) ? course : ToSummary(course));
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CourseRequest request)
    {
        if (request.EndDate < request.StartDate)
            return BadRequest("Дата окончания не может быть раньше даты начала.");

        Guid? teacherId;
        if (User.IsInRole("Teacher"))
        {
            teacherId = User.GetUserId();
        }
        else
        {
            var error = await ValidateTeacherAsync(request.TeacherId);
            if (error is not null)
                return error;
            teacherId = request.TeacherId;
        }

        var course = new Course
        {
            Title = request.Title,
            Description = request.Description,
            Topic = request.Topic,
            TeacherId = teacherId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            PassingScore = request.PassingScore
        };

        var created = _repo.Add(course);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, CourseRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();
        if (!CanManage(course))
            return Forbid();

        if (request.EndDate < request.StartDate)
            return BadRequest("Дата окончания не может быть раньше даты начала.");

        if (User.IsInRole("Admin") && request.TeacherId != course.TeacherId)
        {
            var error = await ValidateTeacherAsync(request.TeacherId);
            if (error is not null)
                return error;
            course.TeacherId = request.TeacherId;
        }

        course.Title = request.Title;
        course.Description = request.Description;
        course.Topic = request.Topic;
        course.StartDate = request.StartDate;
        course.EndDate = request.EndDate;
        course.PassingScore = request.PassingScore;

        _repo.Save();
        return Ok(course);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();
        if (!CanManage(course))
            return Forbid();

        if (_enrollmentRepository.GetByCourse(course.Id).Any())
            return Conflict("Нельзя удалить курс, на который есть записи.");

        _repo.Delete(id);
        return NoContent();
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/copy")]
    public IActionResult CloneById(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();
        if (!CanManage(course))
            return Forbid();

        var copy = _repo.Add(course.Clone());
        return CreatedAtAction(nameof(GetById), new { id = copy.Id }, copy);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/materials")]
    public IActionResult AddMaterial(Guid id, CreateMaterialRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();
        if (!CanManage(course))
            return Forbid();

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

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost("{id:guid}/assignments")]
    public IActionResult AddAssignment(Guid id, AssignmentRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();
        if (!CanManage(course))
            return Forbid();

        if (request.Deadline > course.EndDate)
            return BadRequest("Срок выполнения не может быть позже даты окончания курса.");

        var assignment = new Assignment
        {
            Title = request.Title,
            Description = request.Description,
            Deadline = request.Deadline
        };

        course.Assignments.Add(assignment);
        _repo.Save();
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, assignment);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpGet("{id:guid}/students")]
    public IActionResult GetStudents(Guid id)
    {
        var course = _repo.GetById(id);
        if (course is null)
            return NotFound();
        if (!CanManage(course))
            return Forbid();

        var result = _enrollmentRepository.GetByCourse(id)
            .Select(e => new { e.StudentId, e.Status, e.EnrolledAt })
            .ToList();

        return Ok(result);
    }

    [Authorize(Roles = "Student")]
    [HttpGet("{id:guid}/content")]
    public IActionResult GetContent(Guid id)
    {
        var studentId = User.GetUserId();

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

    private bool CanManage(Course course) =>
        User.IsInRole("Admin") ||
        (User.IsInRole("Teacher") && course.TeacherId == User.GetUserId());

    private static object ToSummary(Course c) => new
    {
        c.Id,
        c.Title,
        c.Description,
        c.Topic,
        c.TeacherId,
        c.StartDate,
        c.EndDate,
        c.PassingScore,
        MaterialsCount = c.Materials.Count,
        AssignmentsCount = c.Assignments.Count
    };

    private async Task<IActionResult?> ValidateTeacherAsync(Guid? teacherId)
    {
        if (teacherId is null)
            return null;

        UserInfo? teacher;
        try
        {
            teacher = await _users.GetUserAsync(teacherId.Value);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Сервис пользователя недоступен.");
        }

        if (teacher is null || teacher.Role != "Teacher")
            return BadRequest("Указанный пользователь не найден или не является преподавателем.");

        return null;
    }
}
