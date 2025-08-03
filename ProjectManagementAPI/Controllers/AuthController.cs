using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.Dtos;
using ProjectManagementAPI.Models;
using ProjectManagementAPI.Services;
using System.Security.Cryptography;
using System.Text;

namespace ProjectManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ProjectDbContext projectDbContext;
        private readonly JwtService jwtService;

        public AuthController(ProjectDbContext projectDbContext, JwtService jwtService)
        {
            this.projectDbContext = projectDbContext;
            this.jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var emailExists = await projectDbContext.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailExists) return BadRequest("Email already registered.");

            if (!Enum.TryParse<UserRole>(dto.Role, true, out var role))
                return BadRequest("Invalid role.");

            var hashedPwd = HashPassword(dto.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = hashedPwd,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            projectDbContext.Users.Add(user);
            await projectDbContext.SaveChangesAsync();

            return Ok("User registered.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await projectDbContext.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            var token = jwtService.GenerateToken(user);
            return Ok(new { token });
        }
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string input, string hashed) =>
            HashPassword(input) == hashed;
    }
}
