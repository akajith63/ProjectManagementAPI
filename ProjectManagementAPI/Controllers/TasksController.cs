using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementAPI.Models;
using System.Security.Claims;
using System;
using ProjectManagementAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ProjectDbContext projectDbContext;

        public TasksController(ProjectDbContext projectDbContext)
        {
            this.projectDbContext = projectDbContext;
        }


        [HttpGet("projects/{projectId}/tasks")]
        [Authorize]
        public async Task<IActionResult> GetTasksForProject(Guid projectId)
        {
            var project = await projectDbContext.Projects.FindAsync(projectId);
            if (project == null) return NotFound("Project not found.");

            var tasks = await projectDbContext.ProjectTasks
                .Where(t => t.ProjectId == projectId).ToListAsync();

            return Ok(tasks);
        }
        
        [HttpPost("projects/{projectId}/tasks")]
        [Authorize(Roles = "Admin,ProjectManager,Developer")]
        public async Task<IActionResult> CreateTask(Guid projectId, [FromBody] ProjectTask task)
        {
            var project = await projectDbContext.Projects.FindAsync(projectId);
            if (project == null) return NotFound("Project not found.");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role);
                        
            if (role != "Admin" &&
                project.ProjectManagerId != userId &&
                !project.DeveloperIds.Contains(userId))
            {
                return Forbid("You're not assigned to this project.");
            }

            task.Id = Guid.NewGuid();
            task.ProjectId = projectId;
            task.CreatedAt = DateTime.UtcNow;

            projectDbContext.ProjectTasks.Add(task);
            await projectDbContext.SaveChangesAsync();

            return Ok(task);
        }
        
        [HttpPut("tasks/{id}")]
        [Authorize(Roles = "Admin,ProjectManager,Developer")]
        public async Task<IActionResult> UpdateTask(Guid id, [FromBody] ProjectTask updated)
        {
            var task = await projectDbContext.ProjectTasks.FindAsync(id);
            if (task == null) return NotFound();

            var project = await projectDbContext.Projects.FindAsync(task.ProjectId);
            if (project == null) return NotFound("Project not found.");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (role != "Admin" &&
                project.ProjectManagerId != userId &&
                !project.DeveloperIds.Contains(userId))
            {
                return Forbid("You're not assigned to this project.");
            }

            task.Title = updated.Title;
            task.Description = updated.Description;
            task.Status = updated.Status;
            task.DueDate = updated.DueDate;
            task.AssignedToId = updated.AssignedToId;
            task.CreatedAt = DateTime.UtcNow;

            await projectDbContext.SaveChangesAsync();
            return Ok(task);
        }
        
        [HttpDelete("tasks/{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var task = await projectDbContext.ProjectTasks.FindAsync(id);
            if (task == null) return NotFound();

            var project = await projectDbContext.Projects.FindAsync(task.ProjectId);
            if (project == null) return NotFound("Project not found.");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role);
            
            if (role != "Admin" && project.ProjectManagerId != userId)
                return Forbid("Only Admin or owning PM can delete.");

            projectDbContext.ProjectTasks.Remove(task);
            await projectDbContext.SaveChangesAsync();
            return Ok("Task deleted.");
        }

    }
}
