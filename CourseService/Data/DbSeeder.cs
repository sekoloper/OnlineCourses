using CourseService.Courses;

namespace CourseService.Data;

public static class DbSeeder
{
    public static void Seed(CourseDbContext db)
    {
        if (db.Courses.Any()) return;

        db.Courses.AddRange(
        new Course
        {
            Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-111111111111"),
            Title = "Основы C#",
            Description = "Базовый курс по языку C#",
            Topic = "Программирование",
            StartDate = new DateOnly(2026, 11, 1),
            EndDate = new DateOnly(2027, 1, 31),
            PassingScore = 60,
            Materials = new List<Material>
            {
                new VideoMaterial
                {
                    Title = "Введение",
                    Url = "https://example.com/csharp/intro.mp4"
                },
                new LinkMaterial
                {
                    Title = "Типы данных",
                    Url = "https://example.com/csharp/types"
                },
            },
            Assignments = new List<Assignment>
            {
                new Assignment()
                {
                    Title = "Первая программа",
                    Description = "Написать консольное приложение",
                    Deadline = new DateOnly(2026, 11, 15),
                }
            }
        },
        new Course
        {
            Id = Guid.Parse("22222222-bbbb-bbbb-bbbb-222222222222"),
            Title = "Основы C++",
            Description = "Базовый курс по языку C++",
            Topic = "Программирование",
            StartDate = new DateOnly(2026, 11, 2),
            EndDate = new DateOnly(2027, 2, 1),
            PassingScore = 60,
            Materials = new List<Material>
            {
                new VideoMaterial
                {
                    Title = "Введение",
                    Url = "https://example.com/cpp/intro.mp4"
                },
                new LinkMaterial
                {
                    Title = "Типы данных",
                    Url = "https://example.com/cpp/types"
                },
            },
            Assignments = new List<Assignment>
            {
                new Assignment()
                {
                    Title = "Первая программа",
                    Description = "Написать консольное приложение",
                    Deadline = new DateOnly(2026, 11, 16),
                }
            }
        }
        );
        db.SaveChanges();
    }
}