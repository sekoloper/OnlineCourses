namespace CourseService.Enrollments;

public class CompletedState : IEnrollmentState
{
    public string Name => "completed";
    
    public void Start(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя начать уже завершённый курс");
    
    public void Complete(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя завершить уже завершённый курс");
    
    public void Fail(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя провалить уже завершённый курс");
}