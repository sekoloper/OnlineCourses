using CourseService.Courses;
using CourseService.Enrollments;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Data;

public class CourseDbContext : DbContext
{
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Assignment> Assignments { get; set; } = null!;
    //public DbSet<Enrollment> Enrollments { get; set; } = null!;
    public DbSet<Material> Materials { get; set; } = null!;
    
    public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VideoMaterial>();
        modelBuilder.Entity<PhotoMaterial>();
        modelBuilder.Entity<LinkMaterial>();

        modelBuilder.Entity<Material>()
                        .HasDiscriminator<string>("MaterialType")
                        .HasValue<VideoMaterial>("video")
                        .HasValue<PhotoMaterial>("photo")
                        .HasValue<LinkMaterial>("link");
    }
}