using NotificationService.Data;

namespace NotificationService.Notifications;

public class EfNotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _db;

    public EfNotificationRepository(NotificationDbContext db) => _db = db;

    public Notification Add(Notification notification)
    {
        _db.Notifications.Add(notification);
        _db.SaveChanges();
        return notification;
    }

    public Notification? GetById(Guid id) =>
        _db.Notifications.FirstOrDefault(n => n.Id == id);

    public IReadOnlyList<Notification> GetByUser(Guid userId, bool unreadOnly) =>
        _db.Notifications
            .Where(n => n.UserId == userId && (!unreadOnly || n.Status == NotificationStatus.Unread))
            .OrderByDescending(n => n.SentAt)
            .ToList();

    public void Save() => _db.SaveChanges();
}
