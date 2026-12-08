using AuthApi.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await db.Database.EnsureCreatedAsync();

        foreach (var (name, description) in new[]
                 {
                     (RoleNames.Admin, "Адміністратор: керує ролями та користувачами"),
                     (RoleNames.User, "Звичайний користувач")
                 })
        {
            if (!await db.Roles.AnyAsync(r => r.Name == name))
                db.Roles.Add(new Role { Name = name, Description = description });
        }
        await db.SaveChangesAsync();

        string adminEmail = configuration["Seed:AdminEmail"] ?? "admin@api.local";
        if (!await db.Users.AnyAsync(u => u.Email == adminEmail))
        {
            var admin = new User { Email = adminEmail, UserName = "admin" };
            admin.PasswordHash = hasher.HashPassword(admin, configuration["Seed:AdminPassword"] ?? "Admin123!");
            admin.Roles = await db.Roles.ToListAsync(); // Admin + User
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}
