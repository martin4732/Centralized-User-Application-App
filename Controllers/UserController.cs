using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using UsersApp.Data;
using UsersApp.DTO;
using UsersApp.DRO;
using UsersApp.Models;
using UsersApp.Controllers;
using System.Security.Cryptography;
using System.Text;

namespace UsersApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
       
        private readonly AppDbContext dbContext;

        public UserController(AppDbContext appContext)
        {
            dbContext = appContext;
        }

        [HttpPost]
        public IActionResult CreateUser(CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName)||
                string.IsNullOrWhiteSpace(dto.Email)||
                string.IsNullOrWhiteSpace(dto.FullName)||
                string.IsNullOrWhiteSpace(dto.Password) 
            )
            {
                return BadRequest ("Please fill all the required fields");
            }
            
            var existingUser = dbContext.Users.FirstOrDefault(u => u.UserName == dto.UserName);

            if (existingUser != null)
            {
                return BadRequest ("The user already exist");
            }

            var creatingNewUser = new User
            
            {
                UserName = dto.UserName,
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHarshed = HarshedPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            
            };

            dbContext.Users.Add(creatingNewUser);
            dbContext.SaveChanges();


            return Ok(new
            {
                creatingNewUser.UserName,
                creatingNewUser.FullName,
                creatingNewUser.Email,
                creatingNewUser.IsActive
            });
        }

         [HttpGet]
        public IActionResult GetUsers()
        {
            var users = dbContext.Users
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.FullName,
                    u.Email,
                    u.IsActive,
                    u.CreatedAt,
                    u.UpdatedAt
                })
                .ToList();

            return Ok(users);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UserResponseDro dro)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            user.UserName = dro.UserName;
            user.FullName = dro.FullName;
            user.Email = dro.Email;
            user.UpdatedAt = DateTime.UtcNow;
        

        var userResponse = new UserResponseDro
        {
            UserName = dro.UserName,
            FullName = dro.FullName,
            Email = dro.Email    
            
        };
        
            dbContext.SaveChanges();

            return Ok(userResponse);
            
        }

        [HttpPut("deactivate/{id}")]
        public IActionResult DeactivateUser(int id)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            if (!user.IsActive)
            {
                return BadRequest("User is already deactivated");
            }

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;

            dbContext.SaveChanges();

            return Ok(new
            {
                message = "User deactivated successfully",
                user.Id,
                user.UserName,
                user.FullName,
                user.Email,
                user.IsActive
            });
        }

        private string HarshedPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);   
    
        }
    }
}