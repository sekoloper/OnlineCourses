namespace UserService.Users;

public interface ITokenService
{
    string CreateToken(User user);
}