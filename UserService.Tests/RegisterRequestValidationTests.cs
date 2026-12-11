using System.ComponentModel.DataAnnotations;
using UserService.Users;

namespace UserService.Tests;

[TestFixture]
public class RegisterRequestValidationTests
{
    private static RegisterRequest ValidRequest() => new()
    {
        Email = "anna@example.com",
        Password = "password123",
        DisplayName = "Анна"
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
        // Act
        var errors = Validate(ValidRequest());

        // Assert
        Assert.That(errors, Is.Empty);
    }

    [TestCase(8)]
    [TestCase(9)]
    [TestCase(64)]
    public void Validate_PasswordLengthAtOrAboveMinimum_HasNoErrors(int length)
    {
        // Arrange
        var request = ValidRequest();
        request.Password = new string('a', length);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Empty);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(7)]
    public void Validate_PasswordShorterThanMinimum_HasError(int length)
    {
        // Arrange
        var request = ValidRequest();
        request.Password = new string('a', length);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }

    [TestCase("abc")]
    [TestCase("")]
    [TestCase("@example.com")]
    [TestCase("anna@")]
    public void Validate_InvalidEmail_HasError(string email)
    {
        // Arrange
        var request = ValidRequest();
        request.Email = email;

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Validate_EmptyDisplayName_HasError(string name)
    {
        // Arrange
        var request = ValidRequest();
        request.DisplayName = name;

        // Act
        var errors = Validate(request);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }
}
