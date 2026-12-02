using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<ProjectTask> ProjectTasks { get; set; } = null!;
    public DbSet<ProjectComment> ProjectComments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // use date columns for the two dates
        modelBuilder.Entity<Project>().Property(p=>p.StartDate).HasColumnType("date");
        modelBuilder.Entity<Project>().Property(p => p.EndDate).HasColumnType("date");
        // Keep the ICE1 column size so existing records survive the 500-character form validation.
        modelBuilder.Entity<Project>().Property(p => p.Description).HasMaxLength(1000);
        modelBuilder.Entity<ProjectTask>().HasOne(task => task.Project).WithMany(project => project.Tasks)
            .HasForeignKey(task => task.ProjectId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProjectComment>().HasOne(comment => comment.Project).WithMany()
            .HasForeignKey(comment => comment.ProjectId).IsRequired().OnDelete(DeleteBehavior.Cascade);
    }
}
