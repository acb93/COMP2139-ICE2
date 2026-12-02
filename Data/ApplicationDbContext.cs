using COMP2139.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<ProjectTask> ProjectTasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // use date columns for the two dates
        modelBuilder.Entity<Project>().Property(p=>p.StartDate).HasColumnType("date");
        modelBuilder.Entity<Project>().Property(p => p.EndDate).HasColumnType("date");
        modelBuilder.Entity<ProjectTask>().HasOne(task => task.Project).WithMany(project => project.Tasks)
            .HasForeignKey(task => task.ProjectId).IsRequired().OnDelete(DeleteBehavior.Cascade);
    }
}
