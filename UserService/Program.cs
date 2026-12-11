using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserService.Data;
using UserService.Users;

namespace UserService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<UserDbContext>(options =>
                        options.UseNpgsql(builder.Configuration.GetConnectionString("UserDb")));
        
        builder.Services.AddScoped<IUserRepository, EfUserRepository>();
        builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        
        builder.Services.AddSingleton<ITokenService, JwtTokenService>();

        builder.Services
                        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                        .AddJwtBearer(options =>
                        {
                            options.MapInboundClaims = false;
                            options.TokenValidationParameters = new TokenValidationParameters
                            {
                                            ValidateIssuer = true,
                                            ValidIssuer = builder.Configuration["Jwt:Issuer"],
                                            ValidateAudience = true,
                                            ValidAudience = builder.Configuration["Jwt:Audience"],
                                            ValidateLifetime = true,
                                            ValidateIssuerSigningKey = true,
                                            IssuerSigningKey = new SymmetricSecurityKey(
                                                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
                                            NameClaimType = "sub",
                                            RoleClaimType = "role"
                            };
                        });
        builder.Services.AddAuthorization();
        
        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
            db.Database.Migrate();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
            UserSeeder.Seed(db, hasher, builder.Configuration);
        }

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}