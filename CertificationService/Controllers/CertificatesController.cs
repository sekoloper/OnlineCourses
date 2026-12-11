using System.Net;
using System.Text;
using CertificationService.Auth;
using CertificationService.Certificates;
using CertificationService.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CertificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CertificatesController : ControllerBase
{
    private readonly ICertificateRepository _repo;
    private readonly IUserClient _users;

    public CertificatesController(ICertificateRepository repo, IUserClient users)
    {
        _repo = repo;
        _users = users;
    }

    // Выдача удостоверения: вызывается Сервисом курса при завершении курса (токен преподавателя пересылается)
    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    public async Task<IActionResult> Issue(IssueCertificateRequest request)
    {
        if (request.StudentId == Guid.Empty || request.CourseId == Guid.Empty)
            return BadRequest("Нужно указать studentId и courseId.");

        // Повторный вызов безопасен: возвращаем уже выданное удостоверение
        var existing = _repo.Find(request.StudentId, request.CourseId);
        if (existing is not null)
            return Ok(ToResponse(existing));

        var user = await _users.GetUserAsync(request.StudentId);
        if (user.StatusCode == HttpStatusCode.NotFound)
            return BadRequest("Студент не найден.");
        if (user.StatusCode != HttpStatusCode.OK)
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Сервис пользователя недоступен.");
        if (user.Value!.Role != "Student")
            return BadRequest("Удостоверение выдаётся только студенту.");

        var certificate = new Certificate
        {
            StudentId = request.StudentId,
            StudentName = user.Value.DisplayName,
            CourseId = request.CourseId,
            CourseTitle = request.CourseTitle,
            FinalGrade = request.FinalGrade
        };

        _repo.Add(certificate);
        return CreatedAtAction(nameof(GetById), new { id = certificate.Id }, ToResponse(certificate));
    }

    // Мои удостоверения
    [Authorize(Roles = "Student")]
    [HttpGet]
    public IActionResult GetMine() =>
        Ok(_repo.GetByStudent(User.GetUserId()).Select(ToResponse).ToList());

    [Authorize]
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var certificate = _repo.GetById(id);
        if (certificate is null)
            return NotFound();
        if (!CanAccess(certificate))
            return Forbid();

        return Ok(ToResponse(certificate));
    }

    // Скачивание удостоверения текстовым файлом
    [Authorize]
    [HttpGet("{id:guid}/download")]
    public IActionResult Download(Guid id)
    {
        var certificate = _repo.GetById(id);
        if (certificate is null)
            return NotFound();
        if (!CanAccess(certificate))
            return Forbid();

        var text =
            $"УДОСТОВЕРЕНИЕ № {certificate.Id}\n\n" +
            "Настоящим подтверждается, что\n" +
            $"{certificate.StudentName}\n" +
            $"успешно завершил(а) курс «{certificate.CourseTitle}»\n" +
            $"с итоговой оценкой {certificate.FinalGrade}.\n\n" +
            $"Дата выдачи: {certificate.IssuedAt:dd.MM.yyyy}\n";

        return File(Encoding.UTF8.GetBytes(text), "text/plain; charset=utf-8", $"certificate-{certificate.Id}.txt");
    }

    // Видеть удостоверение может его владелец и администратор
    private bool CanAccess(Certificate certificate) =>
        User.IsInRole("Admin") || certificate.StudentId == User.GetUserId();

    private static CertificateResponse ToResponse(Certificate c) => new(
        c.Id, c.StudentId, c.StudentName, c.CourseId, c.CourseTitle, c.FinalGrade, c.IssuedAt);
}
