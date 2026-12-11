using UserService.Data;

namespace UserService.Users;

public class EfUserRepository : IUserRepository
{
    private readonly UserDbContext _db;
    public EfUserRepository(UserDbContext db) => _db = db;

    public User Add(User user)
    {
        _db.Users.Add(user);
        _db.SaveChanges();
        return user;
    }

    public User? GetByEmail(string email)
    {
        return _db.Users.FirstOrDefault(e => e.Email == email);
    }

    public User? GetById(Guid id)
    {
        return _db.Users.FirstOrDefault(e => e.Id == id);
    }
    
    public void Save() => _db.SaveChanges();
}