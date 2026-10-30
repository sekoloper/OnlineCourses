namespace CourseService.Enrollments;

public class CourseExistsHandler : EnrollmentHandler
{
    public override void Handle(EnrollmentContext context)
    {
        if (context.Course is null)
            throw new InvalidOperationException("Курс не найден.");

        base.Handle(context);
    }
}