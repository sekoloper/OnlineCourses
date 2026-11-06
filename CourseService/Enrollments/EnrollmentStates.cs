namespace CourseService.Enrollments;

public class EnrollmentStates
{
    public static IEnrollmentState FromName(string name) => name switch
    {
                    "enrolled" => new EnrolledState(),
                    "inProgress" => new InProgressState(),
                    "completed" => new CompletedState(),
                    _ => throw new InvalidOperationException($"Неизвестный статус: {name}")
    };
}