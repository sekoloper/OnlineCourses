using Microsoft.EntityFrameworkCore;
using NotificationService.Notifications;

namespace NotificationService.Data;

public class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(e =>
        {
            e.Property(n => n.Id).ValueGeneratedNever();
            e.Property(n => n.Type).IsRequired().HasMaxLength(30);
            e.Property(n => n.Text).IsRequired().HasMaxLength(1000);
            e.Property(n => n.Status).IsRequired().HasMaxLength(10);
            e.HasIndex(n => new { n.UserId, n.SentAt });
        });
    }
}
