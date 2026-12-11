namespace UserService.Users;

public interface IUserRepository
{
    User Add (User user);
    User? GetByEmail (string email);
    User? GetById (Guid id);
    void Save();
}