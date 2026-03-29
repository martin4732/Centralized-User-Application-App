using Microsoft.EntityFrameworkCore;
using UsersApp.Models;
namespace UsersApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<UserApplication> UserApplications { get; set; }
        public DbSet<Role> Roles {get; set;}
        public DbSet<UserRole> UserRoles {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserApplication>()
                .HasOne(ua => ua.Users)
                .WithMany(u => u.UserApplications)
                .HasForeignKey(ua => ua.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserApplication>()
                .HasOne(ua => ua.Application)
                .WithMany(a => a.UserApplications)
                .HasForeignKey(ua => ua.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.userRoles)
                .HasForeignKey(ur =>ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserApplication>()
                .HasIndex(ua => new { ua.UserId, ua.ApplicationId })
                .IsUnique();

            modelBuilder.Entity<UserRole>()
            .HasKey(ur => new{ur.UserId, ur.RoleId});

            
            modelBuilder.Entity<Application>().HasData(
                new Application { Id = 1, 
                ApplicationName = "HR", 
                Description = "Human Resource System",
                CreatedAt = new DateTime(2026, 3, 26, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system" },
                new Application { Id = 2, ApplicationName = "Accounting",
                 Description = "Accounting System" ,
                 CreatedAt = new DateTime(2026, 3, 26, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system"}
            );

             modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, RoleName = "Admin", Description = "Read Only" },
                new Role { Id = 2, RoleName = "Super Admin", Description = "Read and Update" }
            );


        }
    }
}