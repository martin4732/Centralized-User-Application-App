using System.ComponentModel.DataAnnotations;

namespace UsersApp.Models
{
    public class Application
    {
        
        public int Id {get; set;}

        [Required]
        public string ApplicationName {get; set;} = string.Empty;

        public string Description {get; set;}= string.Empty;

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        public string CreatedBy {get; set;} = string.Empty;

        public ICollection<UserApplication> UserApplications { get; set; } = new List<UserApplication>();

    }
}
