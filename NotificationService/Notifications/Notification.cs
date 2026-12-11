namespace NotificationService.Notifications;

public static class NotificationTypes
{
    public const string Feedback = "Feedback";               // обратная связь по работе
    public const string CourseCompleted = "CourseCompleted"; // завершение курса

    public static readonly string[] All = { Feedback, CourseCompleted };
}

public static class NotificationStatus
{
    public const string Unread = "Unread";
    public const string Read = "Read";
}

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }                          // кому адресовано
    public string Type { get; set; } = string.Empty;
    public Guid? RelatedEntityId { get; set; }                // сдача работы или курс
    public string Text { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = NotificationStatus.Unread;
}
