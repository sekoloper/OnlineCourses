namespace CourseService.Enrollments;

public class InProgressState : IEnrollmentState
{
    public string Name => "inProgress";
    
    public void Start(Enrollment enrollment) => 
                    throw new InvalidOperationException("Нельзя начать уже начатый курс");

    public void Complete(Enrollment enrollment)
    {
        enrollment.State = new CompletedState();
    }

    public void Fail(Enrollment enrollment)
    {
        enrollment.State = new FailedState();
    }
}