using Microsoft.EntityFrameworkCore;
using RBACService.Models;

namespace RBACService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin.user", PasswordHash = "...", Role = Role.Admin, Department = "IT" },
            new User { Id = 2, Username = "manager.it", PasswordHash = "...", Role = Role.Manager, Department = "IT" },
            new User { Id = 3, Username = "employee.it", PasswordHash = "...", Role = Role.Employee, Department = "IT" },
            new User { Id = 4, Username = "manager.hr", PasswordHash = "...", Role = Role.Manager, Department = "HR" },
            new User { Id = 5, Username = "employee.hr", PasswordHash = "...", Role = Role.Employee, Department = "HR" }
        );
    }
}
