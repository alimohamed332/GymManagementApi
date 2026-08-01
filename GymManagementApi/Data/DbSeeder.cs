using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> hasher)
    {
        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync()) return;

        var admin = new User
        {
            Name = "Ahmed Hassan",
            Email = "admin@gym.com",
            Role = UserRole.admin
        };
        admin.PasswordHash = hasher.HashPassword(admin, "123456");

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}
