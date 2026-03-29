using Microsoft.AspNetCore.Mvc;
using UsersApp.Data;
using UsersApp.DTO;
using UsersApp.Models;

namespace UsersApp.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class AssignApplicationController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public AssignApplicationController(AppDbContext context)
        {
            dbContext = context;
        }

        [HttpPost("assignapplication")]
        public IActionResult AssignApplication([FromBody] AssignApplicationDto dto)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == dto.UserId);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var application = dbContext.Applications.FirstOrDefault(a => a.Id == dto.ApplicationId);
            if (application == null)
            {
                return NotFound("Application not found");
            }

            var UserExist = dbContext.UserApplications
                .FirstOrDefault(ua => ua.UserId == dto.UserId && ua.ApplicationId == dto.ApplicationId);

            if (UserExist != null)
            {
                return BadRequest("User already assigned to this application");
            }

            var userApplication = new UserApplication
            {
                UserId = dto.UserId,
                ApplicationId = dto.ApplicationId,
                AssignedBy = "system"
            };

            dbContext.UserApplications.Add(userApplication);
            dbContext.SaveChanges();

            return Ok("Application assigned successfully");
        }
    }
}

