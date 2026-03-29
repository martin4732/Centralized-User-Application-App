using Microsoft.AspNetCore.Mvc;
using UsersApp.Data;
using UsersApp.DTO;
using UsersApp.Models;

namespace UsersApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public UserRoleController(AppDbContext context)
        {
            dbContext = context;
        }

        [HttpPost("assignrole")]
        public IActionResult AssignRole([FromBody] AssignRolesDto dto)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == dto.UserId);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var role = dbContext.Roles.FirstOrDefault(r => r.Id == dto.RoleId);
            if (role == null)
            {
                return NotFound("Role not found");
            }

            var existing = dbContext.UserRoles
                .FirstOrDefault(ur => ur.UserId == dto.UserId && ur.RoleId == dto.RoleId);

            if (existing != null)
            {
                return BadRequest("User already has this role");
            }

            var userRole = new UserRole
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId
            };

            dbContext.UserRoles.Add(userRole);
            dbContext.SaveChanges();

            return Ok("Role assigned successfully");
        }
    }
}