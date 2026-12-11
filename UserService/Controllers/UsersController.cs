using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserService.Users;
using Microsoft.AspNetCore.Authorization;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _tokens;

    public UsersController(IUserRepository users, IPasswordHasher<User> hasher,  ITokenService tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request) => CreateUser(request, "Student");

    [Authorize(Roles = "Admin")]
    [HttpPost("teachers")]
    public IActionResult CreateTeacher(RegisterRequest request) => CreateUser(request, "Teacher");

    private IActionResult CreateUser(RegisterRequest request, string role)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (_users.GetByEmail(email) is not null)
            return Conflict("Пользователь с таким email уже существует.");

        var user = new User { Email = email, DisplayName = request.DisplayName, Role = role };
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

        return Ok(new { token = _tokens.CreateToken(user), user = ToResponse(user) });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var user = _users.GetById(id);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    private static UserResponse ToResponse(User user) =>
                    new(user.Id, user.Email, user.DisplayName, user.Role);
    
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var id = Guid.Parse(User.FindFirst("sub")!.Value);
        var user = _users.GetById(id);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }
    
    [Authorize]
    [HttpPut("me")]
    public IActionResult UpdateMe(UpdateProfileRequest request)
    {
        var user = _users.GetById(Guid.Parse(User.FindFirst("sub")!.Value));
        if (user is null)
            return NotFound();

        user.DisplayName = request.DisplayName.Trim();
        _users.Save();
        return Ok(ToResponse(user));
    }
    
    
}