using Microsoft.EntityFrameworkCore;
using TaskManagement.Features.Projects.Entities;
using TaskManagement.Features.Auth.Entities;
using TaskManagement.Features.Tasks.Entities;

namespace TaskManagement.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public DbSet<UserAccount> Users => Set<UserAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<UserAccount>()
            .HasMany(user => user.Projects)
            .WithOne(project => project.Owner)
            .HasForeignKey(project => project.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Project>()
            .HasMany(project => project.Tasks)
            .WithOne(task => task.Project)
            .HasForeignKey(task => task.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TaskItem>()
            .HasQueryFilter(task => !task.IsDeleted);
    }
}
