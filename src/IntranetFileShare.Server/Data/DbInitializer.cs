using BCrypt.Net;
using IntranetFileShare.Server.Data;
using IntranetFileShare.Server.Entities;
using IntranetFileShare.Shared;
using Microsoft.EntityFrameworkCore;

namespace IntranetFileShare.Server.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Users.AnyAsync())
        {
            return;
        }

        var admin = new UserAccount
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            DisplayName = "超级管理员",
            Role = UserRole.SuperAdmin,
            Enabled = true
        };
        db.Users.Add(admin);

        var defaultGroup = new Group { Name = "Default", Description = "默认组" };
        db.Groups.Add(defaultGroup);

        await db.SaveChangesAsync();

        db.UserGroups.Add(new UserGroup { UserId = admin.Id, GroupId = defaultGroup.Id });
        await db.SaveChangesAsync();
    }
}
