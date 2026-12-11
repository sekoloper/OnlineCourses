using System.ComponentModel.DataAnnotations;
using CourseService.Courses;

namespace CourseService.Tests;

[TestFixture]
public class CourseRequestValidationTests
{
    private static CourseRequest ValidRequest() => new()
    {
        Title = "Основы C#",
        Description = "Описание",
        Topic = "Программирование",
        StartDate = new DateOnly(2026, 12, 1),
        EndDate = new DateOnly(2027, 3, 1),
        PassingScore = 60
    };

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    [Test]
    public void Validate_CorrectRequest_HasNoErrors()
    {
        // Arrange
        var request = ValidRequest();

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Empty);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(100)]
    public void Validate_PassingScoreInsideRange_HasNoErrors(int score)
    {
        // Arrange
        var request = ValidRequest();
        request.PassingScore = score;

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Empty);
    }

    [TestCase(-1)]
    [TestCase(101)]
    public void Validate_PassingScoreOutsideRange_HasError(int score)
    {
        // Arrange
        var request = ValidRequest();
        request.PassingScore = score;

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void Validate_EmptyTitle_HasError(string? title)
    {
        // Arrange
        var request = ValidRequest();
        request.Title = title!;

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Validate_EmptyTopic_HasError(string? topic)
    {
        // Arrange
        var request = ValidRequest();
        request.Topic = topic!;

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }
}
