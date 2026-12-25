using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Auth;
using NotificationService.Notifications;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _repo;

    public NotificationsController(INotificationRepository repo) => _repo = repo;

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    public IActionResult Create(CreateNotificationRequest request)
    {
        if (request.UserId == Guid.Empty)
            return BadRequest("Нужно указать userId.");

        if (!NotificationTypes.All.Contains(request.Type))
            return BadRequest($"Неизвестный тип уведомления: {request.Type}.");

        var notification = new Notification
        {
            UserId = request.UserId,
            Type = request.Type,
            RelatedEntityId = request.RelatedEntityId,
            Text = request.Text
        };

        _repo.Add(notification);
        return CreatedAtAction(nameof(GetById), new { id = notification.Id }, ToResponse(notification));
    }

    [Authorize]
    [HttpGet]
    public IActionResult GetMine([FromQuery] bool unreadOnly = false) =>
        Ok(_repo.GetByUser(User.GetUserId(), unreadOnly).Select(ToResponse).ToList());

    [Authorize]
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var notification = _repo.GetById(id);
        if (notification is null)
            return NotFound();
        if (notification.UserId != User.GetUserId())
            return Forbid();

        return Ok(ToResponse(notification));
    }

    [Authorize]
    [HttpPost("{id:guid}/read")]
    public IActionResult MarkAsRead(Guid id)
    {
        var notification = _repo.GetById(id);
        if (notification is null)
            return NotFound();
        if (notification.UserId != User.GetUserId())
            return Forbid();

        notification.Status = NotificationStatus.Read;
        _repo.Save();
        return Ok(ToResponse(notification));
    }

    private static NotificationResponse ToResponse(Notification n) =>
        new(n.Id, n.Type, n.RelatedEntityId, n.Text, n.SentAt, n.Status);
}
