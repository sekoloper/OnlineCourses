using CourseService.Courses;
using CourseService.Enrollments;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Data;

public class CourseDbContext : DbContext
{
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Assignment> Assignments { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;
    public DbSet<Material> Materials { get; set; } = null!;
    public DbSet<AssignmentResult> AssignmentResults { get; set; } = null!;

    
    public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VideoMaterial>();
        modelBuilder.Entity<PhotoMaterial>();
        modelBuilder.Entity<LinkMaterial>();
        modelBuilder.Entity<Course>().Property(c => c.Id).ValueGeneratedNever();
        modelBuilder.Entity<Assignment>().Property(a => a.Id).ValueGeneratedNever();
        modelBuilder.Entity<Material>().Property(m => m.Id).ValueGeneratedNever();

        modelBuilder.Entity<Course>()
                        .HasMany(c => c.Materials).WithOne().OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Course>()
                        .HasMany(c => c.Assignments).WithOne().OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Material>()
                        .HasDiscriminator<string>("MaterialType")
                        .HasValue<VideoMaterial>("video")
                        .HasValue<PhotoMaterial>("photo")
                        .HasValue<LinkMaterial>("link");
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Status).IsRequired().HasMaxLength(20);
            e.Ignore(x => x.State);
            e.HasIndex(x => new { x.StudentId, x.CourseId }).IsUnique();
            e.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId)
                            .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<AssignmentResult>(e =>
        {
            e.Property(r => r.Id).ValueGeneratedNever();
            e.Property(r => r.Grade).HasPrecision(5, 2);
            e.HasIndex(r => new { r.AssignmentId, r.StudentId }).IsUnique();
            e.HasOne<Course>().WithMany().HasForeignKey(r => r.CourseId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}