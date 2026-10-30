using System.Text.Json.Serialization;

namespace CourseService.Enrollments;

public class Enrollment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime EnrolledAt {get; set;} =  DateTime.UtcNow;
    [JsonIgnore]
    public IEnrollmentState State { get; set; } = new EnrolledState();
    
    public string Status => State.Name;

    public void Start() => State.Start(this);
    public void Complete() => State.Complete(this);
    public void Fail() => State.Fail(this);
}