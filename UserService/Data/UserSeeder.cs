using Microsoft.AspNetCore.Identity;
using UserService.Users;

namespace UserService.Data;

public class UserSeeder
{
    public static void Seed(UserDbContext db, IPasswordHasher<User> hasher, IConfiguration config)
    {
        if (db.Users.Any(u => u.Role == "Admin")) return;

        var admin = new User
        {
                        Email = config["Admin:Email"]!.ToLowerInvariant(),
                        DisplayName = "Администратор",
                        Role = "Admin"
        };
        admin.PasswordHash = hasher.HashPassword(admin, config["Admin:Password"]!);

        db.Users.Add(admin);
        db.SaveChanges();
    }
}