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
    public class ProjectsController : ControllerBase
    {
        private readonly ProjectDbContext projectDbContext;

        public ProjectsController(ProjectDbContext projectDbContext)
        {
            this.projectDbContext = projectDbContext;
        }

        
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await projectDbContext.Projects.ToListAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetProjectById(Guid id)
        {
            var project = await projectDbContext.Projects.FindAsync(id);
            if (project == null) return NotFound();
            return Ok(project);
        }
                
        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> CreateProject(Project project)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            project.Id = Guid.NewGuid();
            project.CreatedAt = DateTime.UtcNow;
            project.ProjectManagerId = Guid.Parse(userId!);

            projectDbContext.Projects.Add(project);
            await projectDbContext.SaveChangesAsync();

            return Ok(project);
        }
                
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> UpdateProject(Guid id, Project updatedProject)
        {
            var existing = await projectDbContext.Projects.FindAsync(id);
            if (existing == null) return NotFound("Project not found.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            
            if (role != "Admin" && existing.ProjectManagerId.ToString() != userId)
                return Forbid("Only the project owner or admin can update.");

            existing.Name = updatedProject.Name;
            existing.Description = updatedProject.Description;
            existing.Status = updatedProject.Status;
            existing.DeveloperIds = updatedProject.DeveloperIds;
            existing.CreatedAt = DateTime.UtcNow;

            await projectDbContext.SaveChangesAsync();
            return Ok(existing);
        }
                
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            var project = await projectDbContext.Projects.FindAsync(id);
            if (project == null) return NotFound();

            projectDbContext.Projects.Remove(project);
            await projectDbContext.SaveChangesAsync();
            return Ok("Project deleted.");
        }
    }
}
