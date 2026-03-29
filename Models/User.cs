using System.ComponentModel.DataAnnotations;

namespace UsersApp.Models
{

 public class User
{
    public int Id {get; set;}

    [Required]
    public string UserName {get; set;} = string.Empty;

    [Required]
    public string FullName {get; set;} = string.Empty;

    public string Email {get; set;} = string.Empty;
    [Required]
    public string PasswordHarshed {get; set;} = string.Empty;

    [Required]
    public bool IsActive {get; set;}

    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

    public DateTime UpdatedAt {get; set;} = DateTime.UtcNow;

    public ICollection<UserApplication> UserApplications { get; set; } = new List<UserApplication>();

}   

}
