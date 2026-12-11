using CourseService.Courses;
using CourseService.Enrollments;

namespace CourseService.Tests;

[TestFixture]
public class CourseStatisticsServiceTests
{
    private InMemoryCourseRepository _courses = null!;
    private InMemoryEnrollmentRepository _enrollments = null!;
    private CourseStatisticsService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _courses = new InMemoryCourseRepository();
        _enrollments = new InMemoryEnrollmentRepository();
        _service = new CourseStatisticsService(_courses, _enrollments);
    }

    private Course AddCourse() => _courses.Add(new Course { Title = "Курс" });

    private void AddEnrollment(Course course, string status)
    {
        var enrollment = new Enrollment { StudentId = Guid.NewGuid(), CourseId = course.Id };

        if (status is "inProgress" or "completed" or "failed")
            enrollment.Start();
        if (status == "completed")
            enrollment.Complete();
        if (status == "failed")
            enrollment.Fail();

        _enrollments.Add(enrollment);
    }

    [Test]
    public void Calculate_NoEnrollments_ReturnsZerosWithoutDivisionByZero()
    {
        // Act
        var result = _service.Calculate();

        // Assert
        Assert.That(result.Enrollments.Total, Is.EqualTo(0));
        Assert.That(result.CompletionRate, Is.EqualTo(0m));
        Assert.That(result.Courses, Is.EqualTo(_courses.GetAll().Count));
    }

    [Test]
    public void Calculate_MixedStatuses_CountsEachStatus()
    {
        // Arrange
        var course = AddCourse();
        AddEnrollment(course, "enrolled");
        AddEnrollment(course, "inProgress");
        AddEnrollment(course, "inProgress");
        AddEnrollment(course, "completed");
        AddEnrollment(course, "failed");

        // Act
        var stats = _service.Calculate().ByCourse.Single(c => c.CourseId == course.Id);

        // Assert
        Assert.That(stats.Enrollments.Total, Is.EqualTo(5));
        Assert.That(stats.Enrollments.Enrolled, Is.EqualTo(1));
        Assert.That(stats.Enrollments.InProgress, Is.EqualTo(2));
        Assert.That(stats.Enrollments.Completed, Is.EqualTo(1));
        Assert.That(stats.Enrollments.Failed, Is.EqualTo(1));
        Assert.That(stats.CompletionRate, Is.EqualTo(20m));
    }

    [Test]
    public void Calculate_CompletionRate_IsRoundedToOneDecimal()
    {
        // Arrange
        var course = AddCourse();
        AddEnrollment(course, "completed");
        AddEnrollment(course, "inProgress");
        AddEnrollment(course, "inProgress");

        // Act
        var stats = _service.Calculate().ByCourse.Single(c => c.CourseId == course.Id);

        // Assert
        Assert.That(stats.CompletionRate, Is.EqualTo(33.3m));
    }

    [Test]
    public void Calculate_TwoCourses_TotalsAreSumOfCourses()
    {
        // Arrange
        var first = AddCourse();
        var second = AddCourse();
        AddEnrollment(first, "completed");
        AddEnrollment(first, "failed");
        AddEnrollment(second, "completed");
        AddEnrollment(second, "inProgress");

        // Act
        var result = _service.Calculate();

        // Assert
        Assert.That(result.Enrollments.Total, Is.EqualTo(4));
        Assert.That(result.Enrollments.Completed, Is.EqualTo(2));
        Assert.That(result.CompletionRate, Is.EqualTo(50m));
    }
}
