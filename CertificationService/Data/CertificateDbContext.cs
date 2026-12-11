using CertificationService.Certificates;
using Microsoft.EntityFrameworkCore;

namespace CertificationService.Data;

public class CertificateDbContext : DbContext
{
    public CertificateDbContext(DbContextOptions<CertificateDbContext> options) : base(options) { }

    public DbSet<Certificate> Certificates { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Certificate>(e =>
        {
            e.Property(c => c.Id).ValueGeneratedNever();
            e.Property(c => c.StudentName).IsRequired().HasMaxLength(200);
            e.Property(c => c.CourseTitle).IsRequired().HasMaxLength(200);
            e.Property(c => c.FinalGrade).HasPrecision(5, 2);
            e.HasIndex(c => new { c.StudentId, c.CourseId }).IsUnique();
        });
    }
}
