using CourseService.Courses;
using CourseService.Data;
using CourseService.Enrollments;
using CourseService.Grading;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<EfCourseRepository>();
builder.Services.AddScoped<ICourseRepository>(sp => 
                new LoggingCourseRepository(
                                sp.GetRequiredService<EfCourseRepository>(),
                                sp.GetRequiredService<ILogger<LoggingCourseRepository>>()));

builder.Services.AddSingleton<MaterialFactoryProvider>();
builder.Services.AddSingleton<GradeStrategyProvider>();
builder.Services.AddSingleton<IEnrollmentRepository, InMemoryEnrollmentRepository>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();