using CourseService.Courses;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    private readonly MaterialFactoryProvider _factoryProvider;
    private readonly ICourseContentProvider _contentProvider;
    public CoursesController(
                    ICourseRepository repo, 
                    MaterialFactoryProvider factoryProvider,
                    ICourseContentProvider  contentProvider
                    )
    {
        _repo = repo;
        _factoryProvider = factoryProvider;
        _contentProvider = contentProvider;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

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
}