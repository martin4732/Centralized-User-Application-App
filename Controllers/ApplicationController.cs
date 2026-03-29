using UsersApp.Data;


using Microsoft.AspNetCore.Mvc;
using UsersApp.Models;

namespace UsersApp.Controllers
{
    [ApiController]
     [Route("api/[controller]")]
    public class ApplicationController : ControllerBase
    {
          private readonly AppDbContext dbContext;
        public ApplicationController(AppDbContext application)
        {
            dbContext = application;
        }

        [HttpGet]
        public IActionResult GetApplications()
        {
         var applications = dbContext.Applications.ToList();

            if (applications == null || applications.Count == 0)
            {
                return NotFound("No applications found");
            }

            return Ok(applications);   
        }

    }    


}