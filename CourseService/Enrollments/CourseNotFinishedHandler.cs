namespace CourseService.Enrollments;

public class CourseNotFinishedHandler : EnrollmentHandler
{
    public override void Handle(EnrollmentContext context)
    {
        if (context.Course!.EndDate < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new InvalidOperationException("Курс уже завершён.");
        }
        
        base.Handle(context);
    }
}