using System.Text.Json.Serialization;

namespace CourseService.Enrollments;

public class Enrollment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime EnrolledAt {get; set;} =  DateTime.UtcNow;

    public string Status { get; private set; } = "enrolled";
    
    [JsonIgnore]
    public IEnrollmentState State
    {
        get => EnrollmentStates.FromName(Status); 
        set => Status = value.Name;
    }
    

    public void Start() => State.Start(this);
    public void Complete() => State.Complete(this);
    public void Fail() => State.Fail(this);
}