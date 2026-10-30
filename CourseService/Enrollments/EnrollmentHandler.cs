namespace CourseService.Enrollments;

public abstract class EnrollmentHandler
{
    private EnrollmentHandler? _next;

    public EnrollmentHandler SetNext(EnrollmentHandler next)
    {
        _next = next;
        return next;
    }

    public virtual void Handle(EnrollmentContext context)
    {
        _next?.Handle(context);
    }
}