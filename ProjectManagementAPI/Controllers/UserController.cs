using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.Models;
using System.Security.Claims;

namespace ProjectManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ProjectDbContext projectDbContext;

        public UserController(ProjectDbContext projectDbContext)
        {
            this.projectDbContext = projectDbContext;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers() 
        {
            var users = await projectDbContext.Users.Select(u => new { u.Id, u.Username, u.Email, u.Role, u.CreatedAt }).ToListAsync();
            return Ok(users);
        }

        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUserRole(Guid id, [FromBody] string newRole) 
        {
            var user = await projectDbContext.Users.FindAsync(id);
            if (user == null)
                return NotFound("User not found");

            if (!Enum.TryParse<UserRole>(newRole, true, out var userRole))
                return BadRequest("Invalid role");

            user.Role = userRole;
            user.CreatedAt = DateTime.UtcNow;
            await projectDbContext.SaveChangesAsync();
            return Ok(new { message = "User role updated." });
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var user = await projectDbContext.Users
                .Where(u => u.Id.ToString() == userId)
                .Select(u => new { u.Id, u.Username, u.Email, u.Role, u.CreatedAt }).FirstOrDefaultAsync();

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }
    }
}
