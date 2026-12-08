using AuthApi.Data;
using AuthApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Repositories;

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync();
    Task<Role?> GetByIdAsync(int id);
    Task<Role?> GetByNameAsync(string name);
    Task<bool> ExistsByNameAsync(string name, int? exceptId = null);
    Task AddAsync(Role role);
    Task UpdateAsync(Role role);
    Task DeleteAsync(Role role);
}

public class RoleRepository(AppDbContext db) : IRoleRepository
{
    public Task<List<Role>> GetAllAsync() =>
        db.Roles.AsNoTracking().Include(r => r.Users).OrderBy(r => r.Name).ToListAsync();

    public Task<Role?> GetByIdAsync(int id) =>
        db.Roles.Include(r => r.Users).FirstOrDefaultAsync(r => r.Id == id);

    // порівняння без урахування регістру: "admin" і "Admin" — одна роль
    public Task<Role?> GetByNameAsync(string name) =>
        db.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == name.ToLower());

    public Task<bool> ExistsByNameAsync(string name, int? exceptId = null) =>
        db.Roles.AnyAsync(r => r.Name.ToLower() == name.ToLower() && (exceptId == null || r.Id != exceptId));

    public async Task AddAsync(Role role)
    {
        db.Roles.Add(role);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Role role)
    {
        db.Roles.Update(role);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Role role)
    {
        db.Roles.Remove(role);
        await db.SaveChangesAsync();
    }
}
