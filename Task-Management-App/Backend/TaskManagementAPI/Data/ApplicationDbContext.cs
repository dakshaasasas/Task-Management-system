using Microsoft.EntityFrameworkCore;
using Task = TaskManagementAPI.Models.Task;

namespace TaskManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Task> Tasks { get; set; } = null!; // Initialize non-nullable property

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed some default tasks
            modelBuilder.Entity<Task>().HasData(
                new Task
                {
                    Id = 1,
                    Title = "Setup Project",
                    Description = "Initialize the task management application",
                    Status = Models.TaskStatus.Completed,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    CompletedAt = DateTime.UtcNow.AddDays(-4),
                    UpdatedAt = DateTime.UtcNow.AddDays(-4)
                },
                new Task
                {
                    Id = 2,
                    Title = "Build Backend API",
                    Description = "Create RESTful API with Entity Framework Core",
                    Status = Models.TaskStatus.Completed,
                    CreatedAt = DateTime.UtcNow.AddDays(-4),
                    CompletedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Task
                {
                    Id = 3,
                    Title = "Create Angular Frontend",
                    Description = "Build responsive UI with task management features",
                    Status = Models.TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Task
                {
                    Id = 4,
                    Title = "Implement Dark Mode",
                    Description = "Add light/dark theme toggle",
                    Status = Models.TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new Task
                {
                    Id = 5,
                    Title = "Deploy Application",
                    Description = "Deploy to cloud server",
                    Status = Models.TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
