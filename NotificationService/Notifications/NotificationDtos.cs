using System.ComponentModel.DataAnnotations;

namespace NotificationService.Notifications;

public class CreateNotificationRequest
{
    public Guid UserId { get; set; }

    [Required]
    public string Type { get; set; } = string.Empty;

    public Guid? RelatedEntityId { get; set; }

    [Required, MaxLength(1000)]
    public string Text { get; set; } = string.Empty;
}

public record NotificationResponse(
    Guid Id,
    string Type,
    Guid? RelatedEntityId,
    string Text,
    DateTime SentAt,
    string Status);
