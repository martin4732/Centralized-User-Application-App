using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApp.Controllers.ControllerMethods;
using UsersApp.Data;
using UsersApp.DTO;
using UsersApp.DRO;

namespace UsersApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Usercontroller : ControllerBase
    {
        private readonly AppDbContext dbContext;
         private readonly HashedPassword passwordHelper = new HashedPassword();

        public Usercontroller (AppDbContext appContext)
        {
            dbContext = appContext;
            
        }

        [HttpPost("login")]
        public IActionResult LogIn([FromBody] LoginDto dto)
        {
  
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest("Username and Password fields are required");
            }

            var user = dbContext.Users
                .FirstOrDefault(u => u.UserName == dto.UserName);

            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }

            if (!user.IsActive)
            {
                return Unauthorized("This user account has been deactivated");
            }

            var isValidPassword = passwordHelper.VerifyPassword(dto.Password, user.PasswordHarshed);

            if (!isValidPassword)
            {
                return Unauthorized("Invalid username or password");
            }

            var response = new LoginResponseDro
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive
            };

            return Ok(response);
        }

        }

    }
