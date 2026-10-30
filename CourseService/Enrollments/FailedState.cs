namespace CourseService.Enrollments;

public class FailedState : IEnrollmentState
{
    public string Name => "failed";
    
    public void Start(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя начать уже проваленный курс");
    
    public void Complete(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя завершить уже проваленный курс");
    
    public void Fail(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя провалить уже проваленный курс");
}