namespace CourseService.Enrollments;

public class NotAlreadyEnrolledHandler : EnrollmentHandler
{
    public override void Handle(EnrollmentContext context)
    {
        if (context.ExistingEnrollment is not null)
            throw new InvalidOperationException("Студент уже записан на курс.");
        
        base.Handle(context);
    }
}