using System.ComponentModel.DataAnnotations;

namespace UsersApp.Models
{
    public class Role
    {
        public int Id {get; set;}

        [Required]
        public string RoleName {get; set;} = string.Empty;

        public string Description {get; set;} = string.Empty;

        public ICollection<UserRole> userRoles { get; set; } = new List<UserRole>();

    }
}