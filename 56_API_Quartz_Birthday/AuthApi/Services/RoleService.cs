using AuthApi.Dtos;
using AuthApi.Entities;
using AuthApi.Repositories;

namespace AuthApi.Services;

public interface IRoleService
{
    Task<List<RoleDto>> GetAllAsync();
    Task<RoleDto> GetByIdAsync(int id);
    Task<RoleDto> CreateAsync(RoleRequest request);
    Task<RoleDto> UpdateAsync(int id, RoleRequest request);
    Task DeleteAsync(int id);
}

public class RoleService(IRoleRepository roles) : IRoleService
{
    public async Task<List<RoleDto>> GetAllAsync() =>
        (await roles.GetAllAsync()).Select(ToDto).ToList();

    public async Task<RoleDto> GetByIdAsync(int id) => ToDto(await GetRole(id));

    public async Task<RoleDto> CreateAsync(RoleRequest request)
    {
        string name = request.Name.Trim();
        if (await roles.ExistsByNameAsync(name))
            throw new ConflictException($"Роль \"{name}\" уже існує"); // ім'я ролі має бути унікальним

        var role = new Role { Name = name, Description = request.Description?.Trim() };
        await roles.AddAsync(role);
        return ToDto(role);
    }

    public async Task<RoleDto> UpdateAsync(int id, RoleRequest request)
    {
        var role = await GetRole(id);
        string name = request.Name.Trim();
        if (await roles.ExistsByNameAsync(name, exceptId: id))
            throw new ConflictException($"Роль \"{name}\" уже існує");
        if (IsSystem(role) && !role.Name.Equals(name, StringComparison.Ordinal))
            throw new BadRequestException("Системні ролі Admin і User не можна перейменувати");

        role.Name = name;
        role.Description = request.Description?.Trim();
        await roles.UpdateAsync(role);
        return ToDto(role);
    }

    public async Task DeleteAsync(int id)
    {
        var role = await GetRole(id);
        if (IsSystem(role)) throw new BadRequestException("Системні ролі Admin і User не можна видалити");
        await roles.DeleteAsync(role);
    }

    private async Task<Role> GetRole(int id) =>
        await roles.GetByIdAsync(id) ?? throw new NotFoundException($"Роль з id {id} не знайдено");

    private static bool IsSystem(Role role) => role.Name is RoleNames.Admin or RoleNames.User;

    private static RoleDto ToDto(Role role) => new(role.Id, role.Name, role.Description, role.Users.Count);
}
