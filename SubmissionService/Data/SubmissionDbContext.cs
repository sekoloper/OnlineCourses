using Microsoft.EntityFrameworkCore;
using SubmissionService.Submissions;

namespace SubmissionService.Data;

public class SubmissionDbContext : DbContext
{
    public SubmissionDbContext(DbContextOptions<SubmissionDbContext> options) : base(options) { }

    public DbSet<Submission> Submissions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Submission>(e =>
        {
            e.Property(s => s.Id).ValueGeneratedNever();
            e.Property(s => s.Content).IsRequired().HasMaxLength(10000);
            e.Property(s => s.Comment).HasMaxLength(2000);
            e.Property(s => s.Grade).HasPrecision(5, 2);
            e.HasIndex(s => new { s.AssignmentId, s.StudentId }).IsUnique();
        });
    }
}