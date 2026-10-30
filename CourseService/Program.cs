using CourseService.Courses;
using CourseService.Enrollments;
using CourseService.Grading;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InMemoryCourseRepository>();
builder.Services.AddSingleton<ICourseRepository>(sp => 
                new LoggingCourseRepository(
                                sp.GetRequiredService<InMemoryCourseRepository>(),
                                sp.GetRequiredService<ILogger<LoggingCourseRepository>>()));

builder.Services.AddSingleton<MaterialFactoryProvider>();
builder.Services.AddSingleton<GradeStrategyProvider>();
builder.Services.AddSingleton<IEnrollmentRepository, InMemoryEnrollmentRepository>();

builder.Services.AddSingleton<CourseContentProvider>();
builder.Services.AddSingleton<ICourseContentProvider>(sp =>
                new CourseContentAccessProxy(
                                sp.GetRequiredService<CourseContentProvider>(),
                                sp.GetRequiredService<IEnrollmentRepository>()));
builder.Services.AddSingleton<CourseCompletionFacade>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();