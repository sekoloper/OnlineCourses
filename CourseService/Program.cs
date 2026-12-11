using System.Text;
using CourseService.Auth;
using CourseService.Courses;
using CourseService.Data;
using CourseService.Enrollments;
using CourseService.Grading;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CourseService.Integration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<EfCourseRepository>();
builder.Services.AddScoped<ICourseRepository>(sp => 
                new LoggingCourseRepository(
                                sp.GetRequiredService<EfCourseRepository>(),
                                sp.GetRequiredService<ILogger<LoggingCourseRepository>>()));

builder.Services.AddSingleton<MaterialFactoryProvider>();
builder.Services.AddSingleton<GradeStrategyProvider>();

builder.Services.AddScoped<IEnrollmentRepository, EfEnrollmentRepository>();

builder.Services.AddScoped<CourseContentProvider>();
builder.Services.AddScoped<ICourseContentProvider>(sp =>
                new CourseContentAccessProxy(
                                sp.GetRequiredService<CourseContentProvider>(),
                                sp.GetRequiredService<IEnrollmentRepository>()));
builder.Services.AddScoped<CourseCompletionFacade>();

builder.Services.AddDbContext<CourseDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("CourseDb")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IUserClient, UserClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["Services:UserService"]!));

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
builder.Services.AddScoped<IAssignmentResultRepository, EfAssignmentResultRepository>();
builder.Services.AddScoped<CourseProgressService>();
builder.Services.AddHttpClient<ICertificationClient, CertificationClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["Services:CertificationService"]!));
builder.Services.AddHttpClient<INotificationClient, NotificationClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["Services:NotificationService"]!));
builder.Services.AddScoped<CourseClosingService>();
builder.Services.AddScoped<CourseStatisticsService>();
builder.Services.AddHostedService<CourseClosingWorker>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CourseDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();