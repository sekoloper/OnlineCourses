namespace CourseService.Enrollments;

public class EnrolledState : IEnrollmentState
{
    public string Name => "enrolled";

    public void Start(Enrollment enrollment)
    {
        enrollment.State = new InProgressState();
    }

    public void Complete(Enrollment enrollment) =>
                    throw new InvalidOperationException("Нельзя завершить курс, который ещё не начат.");

    public void Fail(Enrollment enrollment) =>
                    throw new InvalidOperationException("Нельзя провалить курс, который ещё не начат.");
}