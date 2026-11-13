using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace UserService.Users;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _config;
    public JwtTokenService(IConfiguration config) => _config = config;

    public string CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
                        Issuer = _config["Jwt:Issuer"],
                        Audience = _config["Jwt:Audience"],
                        Subject = new ClaimsIdentity(new[]
                        {
                                        new Claim("sub", user.Id.ToString()),
                                        new Claim("email", user.Email),
                                        new Claim("name", user.DisplayName),
                                        new Claim("role", user.Role)
                        }),
                        Expires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpireMinutes"]!)),
                        SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}