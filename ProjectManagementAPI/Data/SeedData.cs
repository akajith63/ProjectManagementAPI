using ProjectManagementAPI.Models;
using System.Text;
using System;
using TaskStatus = ProjectManagementAPI.Models.TaskStatus;
using System.Security.Cryptography;

namespace ProjectManagementAPI.Data
{
    public class SeedData
    {
        public static void SeedDatabase(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ProjectDbContext>();

            if (!db.Users.Any())
            {
                var admin = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@test.com",
                    PasswordHash = Hash("Admin123!"),
                    Role = UserRole.Admin
                };

                var pm = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "pm",
                    Email = "pm@test.com",
                    PasswordHash = Hash("PM123!"),
                    Role = UserRole.ProjectManager
                };

                var dev = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "dev",
                    Email = "dev@test.com",
                    PasswordHash = Hash("Dev123!"),
                    Role = UserRole.Developer
                };

                var viewer = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "viewer",
                    Email = "viewer@test.com",
                    PasswordHash = Hash("Viewer123!"),
                    Role = UserRole.Viewer
                };

                db.Users.AddRange(admin, pm, dev, viewer);
                db.SaveChanges();

                // Add a sample project
                var project = new Project
                {
                    Id = Guid.NewGuid(),
                    Name = "New Web Portal",
                    Description = "Build a portal for clients",
                    ProjectManagerId = pm.Id,
                    DeveloperIds = new List<Guid> { dev.Id },
                    CreatedAt = DateTime.UtcNow,
                    Status = ProjectStatus.InProgress
                };
                db.Projects.Add(project);

                // Add a task to the project
                var task = new ProjectTask
                {
                    Id = Guid.NewGuid(),
                    Title = "Design UI",
                    Description = "Initial UI wireframes",
                    ProjectId = project.Id,
                    AssignedToId = dev.Id,
                    Status = TaskStatus.Todo,
                    CreatedAt = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(7)
                };
                db.ProjectTasks.Add(task);

                db.SaveChanges();
            }
        }

        private static string Hash(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
