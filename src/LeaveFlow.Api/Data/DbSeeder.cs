using LeaveFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var admin = new AppUser
        {
            FullName = "System Admin",
            Email = "admin@leaveflow.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin
        };

        var manager = new AppUser
        {
            FullName = "Priya Sharma",
            Email = "manager@leaveflow.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123"),
            Role = UserRole.Manager
        };

        db.Users.AddRange(admin, manager);
        await db.SaveChangesAsync();

        var employee = new AppUser
        {
            FullName = "Rohan Verma",
            Email = "employee@leaveflow.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
            Role = UserRole.Employee,
            ManagerId = manager.Id
        };

        db.Users.Add(employee);
        await db.SaveChangesAsync();
    }
}
