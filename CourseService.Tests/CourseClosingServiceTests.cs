using CourseService.Courses;
using CourseService.Enrollments;

namespace CourseService.Tests;

[TestFixture]
public class CourseClosingServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private InMemoryCourseRepository _courses = null!;
    private InMemoryEnrollmentRepository _enrollments = null!;
    private CourseClosingService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _courses = new InMemoryCourseRepository();
        _enrollments = new InMemoryEnrollmentRepository();
        _service = new CourseClosingService(_courses, _enrollments);
    }

    private Course AddCourse(DateOnly endDate) =>
        _courses.Add(new Course { Title = "Курс", StartDate = endDate.AddDays(-30), EndDate = endDate });

    private Enrollment AddEnrollment(Course course, string status)
    {
        var enrollment = new Enrollment { StudentId = Guid.NewGuid(), CourseId = course.Id };

        if (status is "inProgress" or "completed" or "failed")
            enrollment.Start();
        if (status == "completed")
            enrollment.Complete();
        if (status == "failed")
            enrollment.Fail();

        return _enrollments.Add(enrollment);
    }

    [Test]
    public void CloseCourse_EndedCourse_FailsEnrolledAndInProgressEnrollments()
    {
        // Arrange
        var course = AddCourse(Today.AddDays(-1));
        var enrolled = AddEnrollment(course, "enrolled");
        var inProgress = AddEnrollment(course, "inProgress");

        // Act
        var failed = _service.CloseCourse(course, Today);

        // Assert
        Assert.That(failed, Is.EqualTo(2));
        Assert.That(_enrollments.GetById(enrolled.Id)!.Status, Is.EqualTo("failed"));
        Assert.That(_enrollments.GetById(inProgress.Id)!.Status, Is.EqualTo("failed"));
    }

    [Test]
    public void CloseCourse_FinishedEnrollments_AreNotTouched()
    {
        // Arrange
        var course = AddCourse(Today.AddDays(-1));
        var completed = AddEnrollment(course, "completed");
        var failedBefore = AddEnrollment(course, "failed");

        // Act
        var failed = _service.CloseCourse(course, Today);

        // Assert
        Assert.That(failed, Is.EqualTo(0));
        Assert.That(_enrollments.GetById(completed.Id)!.Status, Is.EqualTo("completed"));
        Assert.That(_enrollments.GetById(failedBefore.Id)!.Status, Is.EqualTo("failed"));
    }

    [Test]
    public void CloseCourse_CourseEndsToday_ThrowsAndKeepsEnrollments()
    {
        // Граничное значение: курс, который заканчивается сегодня, ещё идёт
        // Arrange
        var course = AddCourse(Today);
        var enrollment = AddEnrollment(course, "inProgress");

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => _service.CloseCourse(course, Today));
        Assert.That(_enrollments.GetById(enrollment.Id)!.Status, Is.EqualTo("inProgress"));
    }

    [Test]
    public void CloseCourse_CourseEndsTomorrow_Throws()
    {
        // Arrange
        var course = AddCourse(Today.AddDays(1));

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => _service.CloseCourse(course, Today));
    }

    [Test]
    public void CloseCourse_CourseEndedYesterdayWithoutEnrollments_ReturnsZero()
    {
        // Arrange
        var course = AddCourse(Today.AddDays(-1));

        // Act
        var failed = _service.CloseCourse(course, Today);

        // Assert
        Assert.That(failed, Is.EqualTo(0));
    }

    [Test]
    public void CloseCourse_CalledTwice_SecondCallChangesNothing()
    {
        // Arrange
        var course = AddCourse(Today.AddDays(-1));
        AddEnrollment(course, "inProgress");
        _service.CloseCourse(course, Today);

        // Act
        var failedSecondTime = _service.CloseCourse(course, Today);

        // Assert
        Assert.That(failedSecondTime, Is.EqualTo(0));
    }

    [Test]
    public void CloseExpiredCourses_MixedCourses_ClosesOnlyEndedOnes()
    {
        // Arrange
        var ended = AddCourse(Today.AddDays(-1));
        var running = AddCourse(Today.AddDays(30));
        var inEnded = AddEnrollment(ended, "inProgress");
        var inRunning = AddEnrollment(running, "inProgress");

        // Act
        var result = _service.CloseExpiredCourses(Today);

        // Assert
        Assert.That(result.ExpiredCourses, Is.EqualTo(1));
        Assert.That(result.FailedEnrollments, Is.EqualTo(1));
        Assert.That(_enrollments.GetById(inEnded.Id)!.Status, Is.EqualTo("failed"));
        Assert.That(_enrollments.GetById(inRunning.Id)!.Status, Is.EqualTo("inProgress"));
    }
}
