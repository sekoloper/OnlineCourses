using System.ComponentModel.DataAnnotations;

namespace CourseService.Courses;

public class CourseRequest
{
    [Required] public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [Required] public string Topic  { get; set; } = string.Empty;
    public Guid? TeacherId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    [Range(0, 100)] public int PassingScore {get; set;}
}