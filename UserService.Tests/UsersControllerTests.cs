using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using UserService.Controllers;
using UserService.Users;

namespace UserService.Tests;

[TestFixture]
public class UsersControllerTests
{
    private IUserRepository _users = null!;
    private IPasswordHasher<User> _hasher = null!;
    private ITokenService _tokens = null!;
    private UsersController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _users = Substitute.For<IUserRepository>();
        _hasher = new PasswordHasher<User>();
        _tokens = Substitute.For<ITokenService>();
        _controller = new UsersController(_users, _hasher, _tokens);
    }

    private static RegisterRequest ValidRegisterRequest(string email = "anna@example.com") => new()
    {
        Email = email,
        Password = "password123",
        DisplayName = "Анна"
    };

    private User CreateUserWithPassword(string password, string role = "Student")
    {
        var user = new User { Email = "anna@example.com", DisplayName = "Анна", Role = role };
        user.PasswordHash = _hasher.HashPassword(user, password);
        return user;
    }

    // ---------- Register ----------

    [Test]
    public void Register_NewEmail_ReturnsCreatedWithStudentRole()
    {
        // Arrange
        _users.GetByEmail(Arg.Any<string>()).Returns((User?)null);

        // Act
        var result = _controller.Register(ValidRegisterRequest());

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
        var body = (UserResponse)((CreatedAtActionResult)result).Value!;
        Assert.That(body.Email, Is.EqualTo("anna@example.com"));
        Assert.That(body.Role, Is.EqualTo("Student"));
    }

    [Test]
    public void Register_NewEmail_StoresHashThatMatchesPasswordNotPlainText()
    {
        // Arrange
        User? saved = null;
        _users.GetByEmail(Arg.Any<string>()).Returns((User?)null);
        _users.Add(Arg.Do<User>(u => saved = u));

        // Act
        _controller.Register(ValidRegisterRequest());

        // Assert
        Assert.That(saved, Is.Not.Null);
        Assert.That(saved!.PasswordHash, Is.Not.EqualTo("password123"));
        Assert.That(
            _hasher.VerifyHashedPassword(saved, saved.PasswordHash, "password123"),
            Is.EqualTo(PasswordVerificationResult.Success));
    }

    [Test]
    public void Register_EmailInMixedCase_StoresEmailInLowerCase()
    {
        // Arrange
        _users.GetByEmail(Arg.Any<string>()).Returns((User?)null);

        // Act
        _controller.Register(ValidRegisterRequest("  ANNA@Example.COM "));

        // Assert
        _users.Received(1).Add(Arg.Is<User>(u => u.Email == "anna@example.com"));
    }

    [Test]
    public void Register_EmailAlreadyExists_ReturnsConflictAndDoesNotSave()
    {
        // Arrange
        _users.GetByEmail("anna@example.com").Returns(CreateUserWithPassword("password123"));

        // Act
        var result = _controller.Register(ValidRegisterRequest());

        // Assert
        Assert.That(result, Is.TypeOf<ConflictObjectResult>());
        _users.DidNotReceive().Add(Arg.Any<User>());
    }

    [Test]
    public void Register_AnyRequest_AlwaysCreatesStudent()
    {
        // Arrange
        _users.GetByEmail(Arg.Any<string>()).Returns((User?)null);

        // Act
        _controller.Register(ValidRegisterRequest());

        // Assert
        _users.Received(1).Add(Arg.Is<User>(u => u.Role == "Student"));
    }

    [Test]
    public void UserResponse_Type_DoesNotHavePasswordHashProperty()
    {
        // Assert
        Assert.That(typeof(UserResponse).GetProperty("PasswordHash"), Is.Null);
    }

    // ---------- CreateTeacher ----------

    [Test]
    public void CreateTeacher_ValidRequest_SavesUserWithTeacherRole()
    {
        // Arrange
        _users.GetByEmail(Arg.Any<string>()).Returns((User?)null);

        // Act
        var result = _controller.CreateTeacher(ValidRegisterRequest("teacher@example.com"));

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
        _users.Received(1).Add(Arg.Is<User>(u => u.Role == "Teacher"));
    }

    [Test]
    public void CreateTeacher_EmailAlreadyExists_ReturnsConflict()
    {
        // Arrange
        _users.GetByEmail("teacher@example.com").Returns(CreateUserWithPassword("password123"));

        // Act
        var result = _controller.CreateTeacher(ValidRegisterRequest("teacher@example.com"));

        // Assert
        Assert.That(result, Is.TypeOf<ConflictObjectResult>());
    }

    // ---------- Login ----------

    [Test]
    public void Login_CorrectPassword_ReturnsOkWithToken()
    {
        // Arrange
        var user = CreateUserWithPassword("password123");
        _users.GetByEmail("anna@example.com").Returns(user);
        _tokens.CreateToken(user).Returns("fake-token");

        // Act
        var result = _controller.Login(new LoginRequest { Email = "anna@example.com", Password = "password123" });

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var value = ((OkObjectResult)result).Value!;
        var token = value.GetType().GetProperty("token")!.GetValue(value);
        Assert.That(token, Is.EqualTo("fake-token"));
    }

    [Test]
    public void Login_EmailInMixedCaseWithSpaces_StillFindsUser()
    {
        // Arrange
        var user = CreateUserWithPassword("password123");
        _users.GetByEmail("anna@example.com").Returns(user);
        _tokens.CreateToken(user).Returns("fake-token");

        // Act
        var result = _controller.Login(new LoginRequest { Email = " ANNA@example.com ", Password = "password123" });

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    public void Login_WrongPassword_ReturnsUnauthorizedAndNoToken()
    {
        // Arrange
        var user = CreateUserWithPassword("password123");
        _users.GetByEmail("anna@example.com").Returns(user);

        // Act
        var result = _controller.Login(new LoginRequest { Email = "anna@example.com", Password = "wrongpassword" });

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
        _tokens.DidNotReceive().CreateToken(Arg.Any<User>());
    }

    [Test]
    public void Login_UnknownEmail_ReturnsUnauthorized()
    {
        // Arrange
        _users.GetByEmail(Arg.Any<string>()).Returns((User?)null);

        // Act
        var result = _controller.Login(new LoginRequest { Email = "nobody@example.com", Password = "password123" });

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [Test]
    public void Login_UnknownEmailAndWrongPassword_ReturnSameMessage()
    {
        // Arrange
        _users.GetByEmail("anna@example.com").Returns(CreateUserWithPassword("password123"));
        _users.GetByEmail("nobody@example.com").Returns((User?)null);

        // Act
        var wrongPassword = (UnauthorizedObjectResult)_controller.Login(
            new LoginRequest { Email = "anna@example.com", Password = "wrongpassword" });
        var unknownEmail = (UnauthorizedObjectResult)_controller.Login(
            new LoginRequest { Email = "nobody@example.com", Password = "password123" });

        // Assert
        Assert.That(wrongPassword.Value, Is.EqualTo(unknownEmail.Value));
    }

    // ---------- GetById ----------

    [Test]
    public void GetById_UnknownId_ReturnsNotFound()
    {
        // Arrange
        _users.GetById(Arg.Any<Guid>()).Returns((User?)null);

        // Act
        var result = _controller.GetById(Guid.NewGuid());

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public void GetById_ExistingUser_ReturnsResponseWithoutPasswordHash()
    {
        // Arrange
        var user = CreateUserWithPassword("password123", "Teacher");
        _users.GetById(user.Id).Returns(user);

        // Act
        var result = _controller.GetById(user.Id);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var body = (UserResponse)((OkObjectResult)result).Value!;
        Assert.That(body.Id, Is.EqualTo(user.Id));
        Assert.That(body.Role, Is.EqualTo("Teacher"));
    }
}
