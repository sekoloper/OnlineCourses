using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using UserService.Users;

namespace UserService.Tests;

[TestFixture]
public class JwtTokenServiceTests
{
    private const string ValidKey = "unit-test-secret-key-with-at-least-32-characters!";

    private static IConfiguration CreateConfig(string? key = ValidKey, string expireMinutes = "60")
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = "UserService",
            ["Jwt:Audience"] = "OnlineCourses",
            ["Jwt:ExpireMinutes"] = expireMinutes
        };

        if (key is not null)
            settings["Jwt:Key"] = key;

        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }

    private static User CreateUser(string role = "Student") => new()
    {
        Email = "anna@example.com",
        DisplayName = "Анна",
        Role = role
    };

    private static JsonWebToken Read(string token) => new JsonWebTokenHandler().ReadJsonWebToken(token);

    [Test]
    public void CreateToken_ValidUser_ContainsIdEmailAndName()
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig());
        var user = CreateUser();

        // Act
        var token = Read(service.CreateToken(user));

        // Assert
        Assert.That(token.Subject, Is.EqualTo(user.Id.ToString()));
        Assert.That(token.GetClaim("email").Value, Is.EqualTo("anna@example.com"));
        Assert.That(token.GetClaim("name").Value, Is.EqualTo("Анна"));
    }

    [TestCase("Student")]
    [TestCase("Teacher")]
    [TestCase("Admin")]
    public void CreateToken_AnyRole_PutsRoleIntoToken(string role)
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig());

        // Act
        var token = Read(service.CreateToken(CreateUser(role)));

        // Assert
        Assert.That(token.GetClaim("role").Value, Is.EqualTo(role));
    }

    [Test]
    public void CreateToken_ValidConfig_SetsIssuerAndAudience()
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig());

        // Act
        var token = Read(service.CreateToken(CreateUser()));

        // Assert
        Assert.That(token.Issuer, Is.EqualTo("UserService"));
        Assert.That(token.Audiences, Does.Contain("OnlineCourses"));
    }

    [Test]
    public void CreateToken_ExpireMinutes60_ExpiresInAboutOneHour()
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig(expireMinutes: "60"));

        // Act
        var token = Read(service.CreateToken(CreateUser()));

        // Assert
        Assert.That(token.ValidTo, Is.EqualTo(DateTime.UtcNow.AddMinutes(60)).Within(1).Minutes);
    }

    [Test]
    public void CreateToken_DoesNotContainPasswordHash()
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig());
        var user = CreateUser();
        user.PasswordHash = "secret-hash-value";

        // Act
        var rawToken = service.CreateToken(user);

        // Assert
        Assert.That(Read(rawToken).Claims.Select(c => c.Value), Does.Not.Contain("secret-hash-value"));
    }

    [Test]
    public void CreateToken_KeyIsTooShort_Throws()
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig(key: "short"));

        // Act + Assert
        Assert.That(() => service.CreateToken(CreateUser()), Throws.Exception);
    }

    [Test]
    public void CreateToken_KeyIsMissing_Throws()
    {
        // Arrange
        var service = new JwtTokenService(CreateConfig(key: null));

        // Act + Assert
        Assert.That(() => service.CreateToken(CreateUser()), Throws.Exception);
    }
}
