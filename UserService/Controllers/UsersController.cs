using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserService.Users;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher<User> _hasher;

    public UsersController(IUserRepository users, IPasswordHasher<User> hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (_users.GetByEmail(email) is not null)
            return Conflict("Пользователь с таким email уже существует.");

        var user = new User { Email = email, DisplayName = request.DisplayName };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _users.Add(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToResponse(user));
    }


    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = _users.GetByEmail(request.Email.Trim().ToLowerInvariant());
        if (user is null)
            return Unauthorized("Неверный email или пароль.");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Неверный email или пароль.");

        return Ok(ToResponse(user));
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var user = _users.GetById(id);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    private static UserResponse ToResponse(User user) =>
                    new(user.Id, user.Email, user.DisplayName, user.Role);
}