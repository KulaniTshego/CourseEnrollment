using CourseEnrollment.Client.Pages;
using CourseEnrollment.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseEnrollment.Server.Data;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed University of Technology style courses
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "Computer Systems Engineering", Description = "Learn microprocessors, embedded systems, and networking fundamentals."},
            new Course { Id = 2, Title = "Civil Engineering", Description = "Covers structural analysis, materials, and sustainable construction." },
            new Course { Id = 3, Title = "Electrical Engineering", Description = "Power systems, electronics, and renewable energy."},
            new Course { Id = 4, Title = "Mechanical Engineering", Description = "Thermodynamics, manufacturing, and design principles." },
            new Course { Id = 5, Title = "Information Technology", Description = "Programming, databases, and cloud systems."},
            new Course { Id = 6, Title = "Business Management", Description = "Principles of management, marketing, and entrepreneurship." },
            new Course { Id = 7, Title = "Hospitality & Tourism Management", Description = "Tourism economics, event planning, and hospitality operations." }
        );
    }
}
