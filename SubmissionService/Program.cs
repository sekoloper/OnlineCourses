using System.Text;
using SubmissionService.Courses;
using SubmissionService.Submissions;
using SubmissionService.Notifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SubmissionService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SubmissionDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("SubmissionDb")));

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

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<ISubmissionRepository, EfSubmissionRepository>();
builder.Services.AddHttpClient<ICourseClient, CourseClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["Services:CourseService"]!));
builder.Services.AddHttpClient<INotificationClient, NotificationClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["Services:NotificationService"]!));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SubmissionDbContext>();
    db.Database.Migrate();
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