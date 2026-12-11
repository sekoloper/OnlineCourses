namespace NotificationService.Notifications;

public interface INotificationRepository
{
    Notification Add(Notification notification);
    Notification? GetById(Guid id);

    // Уведомления пользователя, новые сверху. При unreadOnly только непрочитанные
    IReadOnlyList<Notification> GetByUser(Guid userId, bool unreadOnly);

    void Save();
}
