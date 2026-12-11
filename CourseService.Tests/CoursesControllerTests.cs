using System.Security.Claims;
using CourseService.Auth;
using CourseService.Controllers;
using CourseService.Courses;
using CourseService.Enrollments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace CourseService.Tests;

[TestFixture]
public class CoursesControllerTests
{
    private ICourseRepository _courses = null!;
    private IEnrollmentRepository _enrollments = null!;
    private IUserClient _users = null!;
    private CoursesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _courses = Substitute.For<ICourseRepository>();
        _enrollments = Substitute.For<IEnrollmentRepository>();
        _users = Substitute.For<IUserClient>();

        _controller = new CoursesController(
            _courses,
            new MaterialFactoryProvider(),
            Substitute.For<ICourseContentProvider>(),
            _enrollments,
            _users);

        SetAnonymous();
    }


    private void SetAnonymous() =>
        _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

    private void SetUser(Guid userId, string role)
    {
        var identity = new ClaimsIdentity(
            new[] { new Claim("sub", userId.ToString()), new Claim("role", role) },
            authenticationType: "Test",
            nameType: "sub",
            roleType: "role");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    private static IReadOnlyList<Enrollment> Enrollments(int count) =>
        Enumerable.Range(0, count).Select(_ => new Enrollment()).ToList();

    private static CourseRequest ValidRequest() => new()
    {
        Title = "Основы Python",
        Description = "Курс",
        Topic = "Программирование",
        StartDate = new DateOnly(2026, 12, 1),
        EndDate = new DateOnly(2027, 3, 1),
        PassingScore = 60
    };

    // ---------- GetById ----------

    [Test]
    public void GetById_CourseMissing_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _courses.GetById(id).Returns((Course?)null);

        // Act
        var result = _controller.GetById(id);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public void GetById_AnonymousUser_ReturnsSummaryWithoutMaterials()
    {
        // Arrange
        var course = new Course { Title = "Курс", TeacherId = Guid.NewGuid() };
        course.Materials.Add(new LinkMaterial { Title = "Секрет", Url = "https://example.com/secret" });
        _courses.GetById(course.Id).Returns(course);

        // Act
        var result = _controller.GetById(course.Id);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        Assert.That(((OkObjectResult)result).Value, Is.Not.TypeOf<Course>());
    }

    [Test]
    public void GetById_OwnerTeacher_ReturnsFullCourse()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        var course = new Course { Title = "Курс", TeacherId = teacherId };
        _courses.GetById(course.Id).Returns(course);
        SetUser(teacherId, "Teacher");

        // Act
        var result = _controller.GetById(course.Id);

        // Assert
        Assert.That(((OkObjectResult)result).Value, Is.SameAs(course));
    }

    // ---------- Delete ----------

    [Test]
    public void Delete_CourseMissing_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _courses.GetById(id).Returns((Course?)null);
        SetUser(Guid.NewGuid(), "Teacher");

        // Act
        var result = _controller.Delete(id);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public void Delete_TeacherIsNotOwner_ReturnsForbidAndDoesNotDelete()
    {
        // Arrange
        var course = new Course { TeacherId = Guid.NewGuid() };
        _courses.GetById(course.Id).Returns(course);
        SetUser(Guid.NewGuid(), "Teacher");

        // Act
        var result = _controller.Delete(course.Id);

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());
        _courses.DidNotReceive().Delete(Arg.Any<Guid>());
    }

    [Test]
    public void Delete_OwnerWithEnrollments_ReturnsConflictAndDoesNotDelete()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        var course = new Course { TeacherId = teacherId };
        _courses.GetById(course.Id).Returns(course);
        _enrollments.GetByCourse(course.Id).Returns(Enrollments(1));
        SetUser(teacherId, "Teacher");

        // Act
        var result = _controller.Delete(course.Id);

        // Assert
        Assert.That(result, Is.TypeOf<ConflictObjectResult>());
        _courses.DidNotReceive().Delete(Arg.Any<Guid>());
    }

    [Test]
    public void Delete_OwnerWithoutEnrollments_DeletesAndReturnsNoContent()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        var course = new Course { TeacherId = teacherId };
        _courses.GetById(course.Id).Returns(course);
        _enrollments.GetByCourse(course.Id).Returns(Enrollments(0));
        SetUser(teacherId, "Teacher");

        // Act
        var result = _controller.Delete(course.Id);

        // Assert
        Assert.That(result, Is.TypeOf<NoContentResult>());
        _courses.Received(1).Delete(course.Id);
    }

    [Test]
    public void Delete_AdminForCourseOfAnotherTeacher_DeletesAndReturnsNoContent()
    {
        // Arrange
        var course = new Course { TeacherId = Guid.NewGuid() };
        _courses.GetById(course.Id).Returns(course);
        _enrollments.GetByCourse(course.Id).Returns(Enrollments(0));
        SetUser(Guid.NewGuid(), "Admin");

        // Act
        var result = _controller.Delete(course.Id);

        // Assert
        Assert.That(result, Is.TypeOf<NoContentResult>());
    }

    // ---------- Create ----------

    [Test]
    public async Task Create_TeacherRole_UsesOwnIdAndSkipsUserService()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        SetUser(teacherId, "Teacher");
        _courses.Add(Arg.Any<Course>()).Returns(call => call.Arg<Course>());

        // Act
        var result = await _controller.Create(ValidRequest());

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
        var created = (Course)((CreatedAtActionResult)result).Value!;
        Assert.That(created.TeacherId, Is.EqualTo(teacherId));
        _ = _users.DidNotReceive().GetUserAsync(Arg.Any<Guid>());
    }

    [Test]
    public async Task Create_AdminWithRealTeacher_ReturnsCreated()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        SetUser(Guid.NewGuid(), "Admin");
        _users.GetUserAsync(teacherId)
            .Returns(Task.FromResult<UserInfo?>(new UserInfo(teacherId, "t@example.com", "Иван", "Teacher")));
        _courses.Add(Arg.Any<Course>()).Returns(call => call.Arg<Course>());
        var request = ValidRequest();
        request.TeacherId = teacherId;

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
    }

    [Test]
    public async Task Create_AdminAssignsStudentAsTeacher_ReturnsBadRequest()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        SetUser(Guid.NewGuid(), "Admin");
        _users.GetUserAsync(studentId)
            .Returns(Task.FromResult<UserInfo?>(new UserInfo(studentId, "s@example.com", "Анна", "Student")));
        var request = ValidRequest();
        request.TeacherId = studentId;

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        _courses.DidNotReceive().Add(Arg.Any<Course>());
    }

    [Test]
    public async Task Create_AdminAssignsUnknownUser_ReturnsBadRequest()
    {
        // Arrange
        SetUser(Guid.NewGuid(), "Admin");
        _users.GetUserAsync(Arg.Any<Guid>()).Returns(Task.FromResult<UserInfo?>(null));
        var request = ValidRequest();
        request.TeacherId = Guid.NewGuid();

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_UserServiceUnavailable_Returns503AndDoesNotSave()
    {
        // Обработка исключений: сосед недоступен
        // Arrange
        SetUser(Guid.NewGuid(), "Admin");
        _users.GetUserAsync(Arg.Any<Guid>()).ThrowsAsync(new HttpRequestException("недоступен"));
        var request = ValidRequest();
        request.TeacherId = Guid.NewGuid();

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(((ObjectResult)result).StatusCode, Is.EqualTo(503));
        _courses.DidNotReceive().Add(Arg.Any<Course>());
    }

    [Test]
    public async Task Create_AdminWithoutTeacher_CreatesCourseWithoutCallingUserService()
    {
        // Граничный случай: преподаватель не указан
        // Arrange
        SetUser(Guid.NewGuid(), "Admin");
        _courses.Add(Arg.Any<Course>()).Returns(call => call.Arg<Course>());
        var request = ValidRequest();
        request.TeacherId = null;

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
        _ = _users.DidNotReceive().GetUserAsync(Arg.Any<Guid>());
    }

    [Test]
    public async Task Create_EndDateBeforeStartDate_ReturnsBadRequest()
    {
        // Arrange
        SetUser(Guid.NewGuid(), "Teacher");
        var request = ValidRequest();
        request.StartDate = new DateOnly(2027, 3, 1);
        request.EndDate = new DateOnly(2026, 12, 1);

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_EndDateEqualsStartDate_ReturnsCreated()
    {
        // Граничное значение: однодневный курс допустим
        // Arrange
        SetUser(Guid.NewGuid(), "Teacher");
        _courses.Add(Arg.Any<Course>()).Returns(call => call.Arg<Course>());
        var request = ValidRequest();
        request.EndDate = request.StartDate;

        // Act
        var result = await _controller.Create(request);

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
    }

    // ---------- Update ----------

    [Test]
    public async Task Update_TeacherIsNotOwner_ReturnsForbidAndDoesNotSave()
    {
        // Arrange
        var course = new Course { TeacherId = Guid.NewGuid() };
        _courses.GetById(course.Id).Returns(course);
        SetUser(Guid.NewGuid(), "Teacher");

        // Act
        var result = await _controller.Update(course.Id, ValidRequest());

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());
        _courses.DidNotReceive().Save();
    }

    // ---------- AddMaterial (Factory Method) ----------

    [Test]
    public void AddMaterial_ValidVideo_AddsMaterialAndSaves()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        var course = new Course { TeacherId = teacherId };
        _courses.GetById(course.Id).Returns(course);
        SetUser(teacherId, "Teacher");
        var request = new CreateMaterialRequest("video", "Урок", "https://example.com/a.mp4");

        // Act
        var result = _controller.AddMaterial(course.Id, request);

        // Assert
        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());
        Assert.That(course.Materials, Has.Count.EqualTo(1));
        _courses.Received(1).Save();
    }

    [Test]
    public void AddMaterial_VideoWithPngUrl_ReturnsBadRequestAndDoesNotSave()
    {
        // Arrange
        var teacherId = Guid.NewGuid();
        var course = new Course { TeacherId = teacherId };
        _courses.GetById(course.Id).Returns(course);
        SetUser(teacherId, "Teacher");
        var request = new CreateMaterialRequest("video", "Плохое", "https://example.com/pic.png");

        // Act
        var result = _controller.AddMaterial(course.Id, request);

        // Assert
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        Assert.That(course.Materials, Is.Empty);
        _courses.DidNotReceive().Save();
    }
}
