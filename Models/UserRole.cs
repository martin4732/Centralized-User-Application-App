namespace UsersApp.Models
{
    
    public class UserRole
    {
        public int Id;
        public int UserId;
        public int RoleId;
        public User Users {get; set;} = null;
        public Role Role {get; set;} = null;

        
    }
}