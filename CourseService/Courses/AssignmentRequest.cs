using System.ComponentModel.DataAnnotations;

namespace CourseService.Courses;

public class AssignmentRequest
{
    [Required] public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly Deadline { get; set; }
}