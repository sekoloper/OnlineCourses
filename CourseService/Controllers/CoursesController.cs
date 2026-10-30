using CourseService.Courses;
using CourseService.Grading;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    private readonly MaterialFactoryProvider _factoryProvider;
    private readonly GradeStrategyProvider _strategyProvider;
    public CoursesController(
                    ICourseRepository repo, 
                    MaterialFactoryProvider factoryProvider,
                    GradeStrategyProvider strategyProvider
                    )
    {
        _repo = repo;
        _factoryProvider = factoryProvider;
        _strategyProvider = strategyProvider;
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
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, material);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:guid}/evaluate")]
    public IActionResult EvaluateById(Guid id, EvaluateRequest request)
    {
        var course = _repo.GetById(id);
        if (course is null) return NotFound();

        try
        {
            var strategy = _strategyProvider.GetStrategy(request.Strategy);
            decimal finalGrade = strategy.Calculate(request.Grades);
            return Ok(new
            {
                            finalGrade = Math.Round(finalGrade, 2),
                            passingScore = course.PassingScore,
                            passed = finalGrade >= course.PassingScore
            });
        }
        
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}