using System.Security.Cryptography.X509Certificates;

namespace UsersApp.Models
{
    
    public class UserApplication
    {
        public int Id {get; set;}

        public int UserId {get; set;}

        public int ApplicationId {get; set;}

        public string AssignedBy {get; set;} = string.Empty;

        public DateTime AssignedAt {get; set;} = DateTime.UtcNow;

        public User Users {get; set;} = null;

        public Application Application {get; set;} = null;

      
    }
}